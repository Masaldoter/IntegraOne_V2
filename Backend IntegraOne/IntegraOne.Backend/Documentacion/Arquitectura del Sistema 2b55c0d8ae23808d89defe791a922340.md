# Arquitectura del Sistema

- **Stack principal:**
    - Backend / Agent / Microservicios: **C# (.NET 8 / .NET Core)**
    - Frontend POS (y app móvil): **Flutter** (iOS / Android / Web / Desktop opcional)
    - Base de datos local: **SQL Server Express** (sucursal)
    - Base de datos central: **Azure SQL Database** / Managed Instance
    - Mensajería / Colas: **Azure Service Bus**
    - Serverless: **Azure Functions** (procesos asíncronos)
    - Almacenamiento de documentos: **Azure Blob Storage**
    - Secret management: **Azure Key Vault**
    - Observability: **Application Insights**, **Azure Monitor**
    - CI/CD: **GitHub Actions** o **Azure DevOps**

## 1. Objetivos del diseño

- Soportar **operación offline** en sucursales y **sincronización** segura y confiable a la nube.
- Evitar duplicados (idempotencia) y ofrecer reconciliación automática.
- Integrar FEL (certificación) con soporte de contingencia.
- Diseño modular (separar POS, API, sync-agent, procesadores de fila).
- Escalable y gestionable en Azure.

## 2. Arquitectura general (texto + diagrama lógico)

### Resumen del flujo (alto nivel)

```
[Flutter POS] <---> [Agent Local (.NET Windows Service)] <-> [SQL Server Express local]
       ↑                                               |
       | (Impresoras, teclado, lector)                  | (envía lotes cuando hay internet)
       |                                               v
       \--------------------------------------------> [Azure Service Bus]
                                                       |
                                           [Azure Function / Processor (.NET)]
                                                       |
                                                 [Azure SQL Database]
                                                       |
                                   [Azure Blob Storage] <---> [Key Vault] (certificados FEL)

```

- El **POS** (Flutter) opera localmente y guarda transacciones en la DB local.
- El **Agent** (C# Windows Service / .NET worker) envía lotes a **Azure Service Bus** o a un endpoint API.
- **Azure Function** o un **worker en AKS/App Service** procesa mensajes, persiste en Azure SQL y llama al certificador FEL.
- PDFs/XML se almacenan en **Blob Storage**. Credenciales en **Key Vault**.

## 3. Componentes y responsabilidades

### 3.1 POS — Flutter app

- Interfaz de ventas, búsqueda de productos, cobros, cierre de caja.
- Opera offline (modo primario): escribe en DB local y encola eventos en tabla `sync_queue`.
- Comunicación con agent vía HTTP local (ej. `http://localhost:5000/api/agent`) o directamente con la DB local.
- Integración con hardware: impresora térmica, lector de código de barras, PIN pad (SDK del proveedor).
- Manejo de configuración por sucursal y autenticación (token local temporal + validación central cuando hay conexión).
- Preferencia: empaqueta la UI con Flutter Desktop (Windows) para instalar en PCs de caja o usar Web/Android si es tablet.

### 3.2 Agent Local — C# (.NET Worker / Windows Service)

- Lee `sync_queue` o tabla `pending` y prepara lotes JSON.
- Envía mensajes a **Azure Service Bus** (topic/queue) o llama la API REST (`/api/sync`).
- Implementa reintentos exponenciales, backoff, dead-letter y logs locales.
- Actualiza estados `is_synced`, `synced_at`, `response_code`.
- Permite consola local de administración (reiniciar cola, ver pendientes).

### 3.3 API Backend — .NET Web API

- Endpoints REST para:
    - Autenticación/Autorización: `/api/auth/login`, `/api/auth/refresh`.
    - Sincronización: `/api/sync/submit-batch`, `/api/sync/status`.
    - Gestión: `/api/companies`, `/api/branches`, `/api/products`, `/api/sales`.
    - FEL: `/api/fel/send` (interna).
- Valida `external_id` para idempotencia.
- Emite eventos a Service Bus si se procesan trabajos pesados.

### 3.4 Processors — Azure Functions / Workers

- Consumen colas de Service Bus: `sales-queue`, `inventory-queue`, `fel-queue`.
- Validación y persistencia en Azure SQL.
- Llamadas a certificador FEL (síncrono o en background).
- Generación y almacenamiento de PDF/XML en Blob Storage.
- Publican retorno de estado (ack) al topic de respuesta o actualizan tabla `sync_status`.

### 3.5 Azure SQL + Blob + Key Vault

- **Azure SQL**: esquema central, índices, stored procedures para reconciliación.
- **Blob**: PDFs/XML por `company/branch/YYYY/MM/...`.
- **Key Vault**: certificados FEL, claves API, credenciales de DB.

---

## 4. Diseño de sincronización (detalle)

### Principios

1. **Idempotencia**: todas las transacciones tienen `external_id` (UUID v4) generado por el POS. El backend verifica y evita duplicados.
2. **Batching**: agent agrupa ventas (por ejemplo, hasta 100 o 5 MB) o envía por evento.
3. **Queue-based**: usar Azure Service Bus para confiabilidad (retries, ordering, dead-letter).
4. **Estado por fila**: `PENDING`, `SENT`, `PROCESSING`, `SYNCED`, `FAILED`.
5. **Conflictos**: se aplican reglas (servidor-central prevalece para precios; inventario: reconciliación FIFO + ajuste automático o manual).

### Flujo (venta offline → nube)

1. POS crea venta con `external_id`, la guarda en local DB (`sales`, `sale_lines`), marca `is_synced = 0`.
2. Agent toma la venta, empaqueta a JSON y la envía a Service Bus `sales-queue`.
3. Azure Function la consume:
    - Valida `external_id`. Si ya existe, marca como duplicate y ack.
    - Persiste en Azure SQL.
    - Si es FEL y procede a certificación, coloca en `fel-queue` y espera respuesta.
4. Azure Function genera PDF/XML y guarda en Blob. Actualiza `fel_document` y cambia estado.
5. Backend publica `sync_result` (éxito/fallo) a topic `sync-results`.
6. Agent consume `sync-results` y actualiza local `is_synced`, `synced_at` y guarda `fel_uuid` si aplica.

---

## 5. Flujo FEL detallado (dos modos)

### Modo A — Certificación desde sucursal (si hay internet)

- POS/Agent envía factura al certificador FEL (API externo) -> obtiene `fel_uuid`, `pdf`, `xml` -> almacena local y envía copia a la nube (opcional) -> marca `is_synced`.

**Ventaja:** latencia baja, independencia del servidor central.

### Modo B — Certificación centralizada (recomendado para control)

- POS envía a Azure (Service Bus).
- Azure Function procesa y llama al certificador FEL (Key Vault para claves).
- Resultado se almacena en Blob y se notifica al agent.

**Contingencia**

- En ambos modos, si no hay conexión con certificador, se deja la factura en `PENDING_FEL`. El processor intentará reintentos automáticos y reportará en dead-letter si falla repetidamente para intervención manual.

---

## 6. Modelo lógico de base de datos (principal — esquema resumido)

### Tablas principales (Azure SQL central; versiones locales

- - ---------- Database: integraone_core ----------
-- Use a consistent schema, e.g. dbo
-- Run in Azure SQL or SQL Server Express

/****** Companies & Branches ******/
CREATE TABLE company (
company_id INT IDENTITY PRIMARY KEY,
name NVARCHAR(200) NOT NULL,
commercial_name NVARCHAR(200) NULL,
nit NVARCHAR(50) NULL,
tax_regime NVARCHAR(100) NULL,
vat_affiliated BIT DEFAULT 0,
address NVARCHAR(300) NULL,
fel_config_id INT NULL,
created_at DATETIME2 DEFAULT SYSUTCDATETIME(),
updated_at DATETIME2 NULL
);

CREATE TABLE branch (
branch_id INT IDENTITY PRIMARY KEY,
company_id INT NOT NULL REFERENCES company(company_id),
name NVARCHAR(200) NOT NULL,
establishment_code_fel NVARCHAR(50) NULL,
nit_override NVARCHAR(50) NULL, -- when company is Individual with branch-specific NIT
timezone NVARCHAR(50) NULL,
address NVARCHAR(300) NULL,
active BIT DEFAULT 1,
created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

- - ---------- Users & Roles ----------
CREATE TABLE role (
role_id INT IDENTITY PRIMARY KEY,
name NVARCHAR(100) NOT NULL,
permissions NVARCHAR(MAX) NULL -- JSON with granular permissions
);

CREATE TABLE user_account (
user_id INT IDENTITY PRIMARY KEY,
branch_id INT NULL REFERENCES branch(branch_id),
company_id INT NULL REFERENCES company(company_id),
username NVARCHAR(100) NOT NULL UNIQUE,
password_hash NVARCHAR(200) NOT NULL,
email NVARCHAR(200) NULL,
role_id INT NULL REFERENCES role(role_id),
active BIT DEFAULT 1,
created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

- - ---------- Products & Catalog ----------
CREATE TABLE product (
product_id INT IDENTITY PRIMARY KEY,
sku NVARCHAR(100) NULL,
name NVARCHAR(250) NOT NULL,
description NVARCHAR(MAX) NULL,
tax_type NVARCHAR(50) NOT NULL, -- e.g. TAXABLE, EXEMPT, SERVICE
default_cost DECIMAL(18,4) NULL,
default_price DECIMAL(18,4) NULL,
uom NVARCHAR(50) NULL, -- unit of measure
active BIT DEFAULT 1,
created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE warehouse (
warehouse_id INT IDENTITY PRIMARY KEY,
branch_id INT NOT NULL REFERENCES branch(branch_id),
name NVARCHAR(150) NOT NULL,
code NVARCHAR(50) NULL
);

CREATE TABLE inventory (
inventory_id INT IDENTITY PRIMARY KEY,
product_id INT NOT NULL REFERENCES product(product_id),
warehouse_id INT NOT NULL REFERENCES warehouse(warehouse_id),
quantity DECIMAL(18,4) DEFAULT 0,
last_cost DECIMAL(18,4) DEFAULT 0,
updated_at DATETIME2 DEFAULT SYSUTCDATETIME(),
UNIQUE(product_id, warehouse_id)
);

- - ---------- Kardex / Inventory Movements ----------
CREATE TABLE inventory_movement (
movement_id INT IDENTITY PRIMARY KEY,
product_id INT NOT NULL REFERENCES product(product_id),
warehouse_id INT NOT NULL REFERENCES warehouse(warehouse_id),
movement_type NVARCHAR(50) NOT NULL, -- IN, OUT, ADJUST, TRANSFER_OUT, TRANSFER_IN
reference NVARCHAR(200) NULL, -- sale id, purchase id, transfer id
quantity DECIMAL(18,4) NOT NULL,
unit_cost DECIMAL(18,4) NULL,
created_by INT NULL REFERENCES user_account(user_id),
created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);
- - ---------- Sales (local + central) ----------
CREATE TABLE sale (
sale_id BIGINT IDENTITY PRIMARY KEY,
external_id UNIQUEIDENTIFIER NOT NULL, -- UUID generated by POS
company_id INT NOT NULL REFERENCES company(company_id),
branch_id INT NOT NULL REFERENCES branch(branch_id),
warehouse_id INT NULL REFERENCES warehouse(warehouse_id),
user_id INT NULL REFERENCES user_account(user_id),
total DECIMAL(18,4) NOT NULL,
status NVARCHAR(50) NOT NULL DEFAULT 'PENDING', -- PENDING, COMPLETED, ANNULLED
is_synced BIT DEFAULT 0,
synced_at DATETIME2 NULL,
created_at DATETIME2 DEFAULT SYSUTCDATETIME(),
notes NVARCHAR(MAX) NULL
);

CREATE TABLE sale_line (
sale_line_id BIGINT IDENTITY PRIMARY KEY,
sale_id BIGINT NOT NULL REFERENCES sale(sale_id) ON DELETE CASCADE,
product_id INT NOT NULL REFERENCES product(product_id),
qty DECIMAL(18,4) NOT NULL,
unit_price DECIMAL(18,4) NOT NULL,
discount DECIMAL(18,4) DEFAULT 0,
line_total AS (qty * unit_price - ISNULL(discount,0)) PERSISTED
);

- - ---------- Payments for a sale ----------
CREATE TABLE sale_payment (
payment_id BIGINT IDENTITY PRIMARY KEY,
sale_id BIGINT NOT NULL REFERENCES sale(sale_id),
payment_type NVARCHAR(50) NOT NULL, -- CASH, CARD, TRANSFER, CREDIT, OTHER
amount DECIMAL(18,4) NOT NULL,
provider_info NVARCHAR(300) NULL, -- card provider, transaction id
created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);
- - ---------- FEL Document / Tax documents ----------
CREATE TABLE fel_document (
fel_id BIGINT IDENTITY PRIMARY KEY,
sale_id BIGINT NOT NULL REFERENCES sale(sale_id) UNIQUE,
fel_uuid NVARCHAR(100) NULL,
status_fel NVARCHAR(50) DEFAULT 'PENDING', -- PENDING, SENT, CERTIFIED, REJECTED
xml_blob_path NVARCHAR(400) NULL,
pdf_blob_path NVARCHAR(400) NULL,
response_code NVARCHAR(50) NULL,
response_message NVARCHAR(MAX) NULL,
sent_at DATETIME2 NULL,
received_at DATETIME2 NULL
);
- - ---------- Sync queue local table (for agent) ----------
CREATE TABLE sync_queue (
queue_id BIGINT IDENTITY PRIMARY KEY,
external_batch_id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
payload_type NVARCHAR(50) NOT NULL, -- SALES_BATCH, INVENTORY_BATCH, FILE_UPLOAD
payload NVARCHAR(MAX) NOT NULL, -- JSON serialized
attempts INT DEFAULT 0,
status NVARCHAR(50) DEFAULT 'PENDING', -- PENDING, SENT, PROCESSING, FAILED, DEAD
created_at DATETIME2 DEFAULT SYSUTCDATETIME(),
last_attempt_at DATETIME2 NULL,
response NVARCHAR(MAX) NULL
);
- - ---------- Transfers between warehouses/sucursales ----------
CREATE TABLE transfer (
transfer_id BIGINT IDENTITY PRIMARY KEY,
company_id INT NOT NULL,
from_warehouse_id INT NOT NULL REFERENCES warehouse(warehouse_id),
to_warehouse_id INT NOT NULL REFERENCES warehouse(warehouse_id),
product_id INT NOT NULL REFERENCES product(product_id),
qty DECIMAL(18,4) NOT NULL,
status NVARCHAR(50) DEFAULT 'SENT', -- SENT, IN_TRANSIT, RECEIVED, REJECTED
created_by INT NULL,
created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);
- - ---------- Purchases & Attachments ----------
CREATE TABLE purchase (
purchase_id BIGINT IDENTITY PRIMARY KEY,
external_id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
company_id INT NOT NULL,
branch_id INT NOT NULL,
supplier NVARCHAR(250) NULL,
total DECIMAL(18,4) NOT NULL,
status NVARCHAR(50) DEFAULT 'RECEIVED',
created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE purchase_line (
purchase_line_id BIGINT IDENTITY PRIMARY KEY,
purchase_id BIGINT NOT NULL REFERENCES purchase(purchase_id) ON DELETE CASCADE,
product_id INT NOT NULL,
qty DECIMAL(18,4) NOT NULL,
unit_cost DECIMAL(18,4) NOT NULL
);

- - Files / Attachments (point to blob path)
CREATE TABLE file_attachment (
file_id BIGINT IDENTITY PRIMARY KEY,
entity_type NVARCHAR(100) NOT NULL, -- PURCHASE, SALE, PRODUCT, OTHER
entity_id BIGINT NOT NULL,
blob_path NVARCHAR(400) NOT NULL, -- e.g. company/{companyId}/purchases/{purchaseId}/invoice.pdf
file_name NVARCHAR(250) NULL,
content_type NVARCHAR(100) NULL,
uploaded_by INT NULL,
uploaded_at DATETIME2 DEFAULT SYSUTCDATETIME()
);
- - ---------- Audit log ----------
CREATE TABLE audit_log (
audit_id BIGINT IDENTITY PRIMARY KEY,
entity NVARCHAR(100) NULL,
entity_id BIGINT NULL,
action NVARCHAR(100) NOT NULL,
user_id INT NULL,
branch_id INT NULL,
details NVARCHAR(MAX) NULL,
created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);
- - ---------- Indexes (examples) ----------
CREATE INDEX IDX_sale_external_id ON sale(external_id);
CREATE INDEX IDX_sale_is_synced ON sale(is_synced);
CREATE INDEX IDX_sync_queue_status ON sync_queue(status);
CREATE INDEX IDX_inventory_product_warehouse ON inventory(product_id, warehouse_id);

> Nota: usar external_id UUID para todas las operaciones que vendrán del POS.
> 

---

## 7. API: Endpoints clave (ejemplos)

### Autenticación

- `POST /api/auth/login` — { username, password } → { access_token, refresh_token }
- `POST /api/auth/refresh` — { refresh_token } → { access_token }

### Sincronización

- `POST /api/sync/batch` — (agent → backend) payload: { external_batch_id, items: [...] }
- `GET /api/sync/status/{external_batch_id}` — consulta estado

### Ventas y FEL (interno)

- `POST /api/sales` — crea venta (backend side, también usado por processors)
- `POST /api/fel/send` — forzar certificación (backend → certificador)
- `GET /api/fel/{fel_uuid}/pdf` — devuelve PDF desde Blob (protected)

### Administración

- `GET /api/companies`, `POST /api/branches`, `GET /api/products`, etc.

**Formato de venta (ejemplo JSON simplificado):**

```json
{
  "external_id": "uuid-v4",
  "company_id": 1,
  "branch_id": 2,
  "user_id": 12,
  "created_at": "2025-11-29T21:00:00Z",
  "total": 124.50,
  "payment_methods": [
    {"type": "CASH", "amount": 50.00},
    {"type": "CARD", "amount": 74.50}
  ],
  "lines": [
    {"sku": "P001", "product_id": 100, "qty": 2, "unit_price": 25.00},
    {"sku": "P010", "product_id": 200, "qty": 1, "unit_price": 74.50}
  ]
}

```

---

## 8. Consideraciones de implementación (C# / Flutter)

### Para .NET (Backend + Agent)

- **Framework:** .NET 8 (LTS recomendada)
- **Libraries:**
    - `Microsoft.Azure.ServiceBus` o `Azure.Messaging.ServiceBus`
    - `Dapper` o `EntityFramework Core (SQL Server)`
    - `Polly` para resiliencia (retries/backoff)
    - `Serilog` para logging (sink a Application Insights / file / blob)
    - `FluentValidation` para validaciones de DTOs
- **Proyectos sugeridos:**
    - `IntegraOne.Api` (Web API)
    - `IntegraOne.Processor` (Functions / worker)
    - `IntegraOne.Agent` (WorkerService / Windows Service)
    - `IntegraOne.Data` (repositorios / EF Core models)
    - `IntegraOne.Shared` (DTOs, contracts)

### Para Flutter (POS)

- **State management:** Provider / Riverpod / BLoC (elige uno; Riverpod recomendado)
- **Local DB:** `sqflite` (SQLite) o `moor/Drift` para esquemas más complejos; si el cliente requiere SQL Server local, el agent puede exponer endpoints locales y la app solo llamará al agent.
- **Packaging:** Build para Windows (si será desktop en cajas), o Android/iOS para tablets.
- **Integración hardware:** plugins nativos o canales platform para SDKs de impresora y PINpad.

---

## 9. Seguridad y cumplimiento

- **HTTPS/TLS** obligatorio en comunicaciones nube ↔ agent.
- **JWT con expiración corta** y refresh tokens.
- **Role-based Authorization** en API con claims por sucursal y rol.
- **Auditoría obligatoria**: acciones sensibles deben registrar `audit_log`.
- **Secrets**: Key Vault para certificados FEL, credenciales de API, cadenas de conexión.
- **Network rules**: IP restrictions para administración; si es crítico, usar VPN/ExpressRoute entre sucursales y Azure.

---

## 10. Backup, HA y monitoreo

- **Azure SQL**: Configure Long-term backup & geo-replication según RTO/RPO.
- **Agent**: guardar backups locales del `.bak` y opcionalmente subir a Blob Storage.
- **Monitoreo**: Application Insights para latencias, excepciones, custom events (sales processed, fel errors).
- **Alertas**: colas con mensajes en dead-letter y alertas en Teams/Email si hay errores FEL repetidos o cola acumulada > threshold.

---

## 11. CI / CD (básico)

- **Repo structure:** `backend/`, `agent/`, `flutter-pos/`, `infra/`
- **Build pipelines:**
    - .NET: build → unit tests → publish Docker image → push to Azure Container Registry → deploy to App Service/AKS
    - Flutter: build APK / EXE → store artifacts → release channel
- **Infra as Code:** Terraform / Bicep para recursos Azure (SQL, Service Bus, App Service, KeyVault, Storage)

---

## 12. Diagrama de despliegue

```mermaid
sequenceDiagram
  participant POS as Flutter POS
  participant LocalDB as SQLLocal
  participant Agent as SyncAgent
  participant ServiceBus as ServiceBus
  participant Processor as AzureFunction
  participant FEL as FEL_Certifier
  participant AzureSQL as AzureSQL

  POS->>LocalDB: insert sale (external_id, is_synced=0)
  Agent->>LocalDB: read pending sale
  Agent->>ServiceBus: push sales-batch
  ServiceBus->>Processor: delivers message
  Processor->>AzureSQL: persist sale
  Processor->>FEL: send for certification
  FEL-->>Processor: fel_uuid + xml/pdf
  Processor->>AzureSQL: store fel_document (paths)
  Processor->>ServiceBus: publish sync-result
  ServiceBus->>Agent: deliver sync-result
  Agent->>LocalDB: mark sale is_synced=1, store fel_uuid

```

```mermaid
stateDiagram-v2
  [*] --> PENDING
  PENDING --> SENT : agent sends
  SENT --> PROCESSING : processor picks
  PROCESSING --> SYNCED : success
  PROCESSING --> FAILED : error
  FAILED --> RETRY : retry
  RETRY --> PROCESSING
  FAILED --> DEAD : attempts_exceeded
  SYNCED --> [*]

```

---

## 13. Checklist técnico para comenzar (prioridad)

1. Crear esquema base en Azure SQL (tablas principales).
2. Implementar DTOs y contrato JSON para `sale` y `sync_batch`.
3. Desarrollar el Agent local (WorkerService) con envío a Service Bus.
4. Crear Azure Function que procese `sales-queue` y persista.
5. Implementar endpoint `POST /api/sync/batch` (para casos sin Service Bus).
6. Desarrollar Flutter POS mínimo viable (buscar productos, añadir línea, cerrar venta local).
7. Integrar FEL (Key Vault + testing con sandbox del certificador).
8. Pruebas de contingencia offline → sincronización → reconciliación.