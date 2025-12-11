# Arquitectura Del Sistema V2

# 1. **Arquitectura del Sistema**

## 1.1 **Stack Tecnológico**

**Backend / Servicios**

- .NET 8 (C#) – API principal
- .NET Worker Service – Sync Agent local
- Azure Functions – Procesadores asíncronos

**Frontend**

- Flutter (POS Escritorio / Móvil / Web)

**Base de Datos**

- SQL Server Express (local por sucursal)
- Azure SQL Database (centralizada)

**Servicios Cloud**

- Azure Service Bus (colas y topics)
- Azure Blob Storage (archivos PDF/XML)
- Azure Key Vault (certificados FEL, secretos)
- Application Insights / Azure Monitor (logs, métricas)
- Azure App Service / Containers (microservicios)

**CI/CD**

- GitHub Actions o Azure DevOps

---

# 2. **Objetivos del Diseño del Sistema**

1. Soportar **operación offline completa** en sucursales.
2. Sincronización **segura, confiable y ordenada** hacia la nube.
3. Evitar datos duplicados usando **idempotencia** a nivel de transacción.
4. Permitir **facturación FEL**, con contingencia cuando no haya Internet.
5. Escalar horizontalmente: multisucursales, multiempresas, gran volumen.
6. Integrar POS, inventarios, compras, bancos, clientes, proveedores, usuarios.
7. Asegurar auditoría, trazabilidad y cumplimiento fiscal.

---

# 3. **Arquitectura General (Descripción Visual)**

```
[FLUTTER POS]
      |
      v
[SQL Server Express Local] ←→ [Agent Local .NET]
      |                                   |
      |                           (Enviar lotes JSON)
      v                                   v
[Sync Queue / Local Pending] → Azure Service Bus → Azure Functions / Processors
                                                  |
                                                  v
                                             Azure SQL Database
                                                  |
                                                  v
                                            Azure Blob Storage

```

### Explicación

- El **POS Flutter** escribe directo en la base local, pudiendo operar sin internet.
- El **Agent .NET** detecta transacciones no sincronizadas, prepara lotes e intenta enviarlos.
- En la nube, **Service Bus** procesa todo mediante **Azure Functions**.
- Todo llega a **Azure SQL** y los documentos FEL se guardan en **Blob Storage**.

---

# 4. **Componentes del Sistema**

## 4.1 **POS – Flutter App**

Funciones principales:

- Registro de ventas
- Cierre de caja
- Integración con impresoras, lectores y POS bancarios
- Manejo de inventario básico
- Modo offline completo
- Encola todo en `sync_queue`
- Autenticación local + remota
- Configuración por sucursal

---

## 4.2 **Agente Local – .NET Worker Service**

Responsabilidades:

- Leer registros pendientes en SQL Server Express
- Agrupar transacciones en lotes JSON
- Enviar a Azure Service Bus o API `/api/sync`
- Manejar reintentos, backoff, dead-letter
- Actualizar estados de sincronización (`is_synced`, `synced_at`)

---

## 4.3 **API Backend – .NET 8**

Endpoints principales:

- `/api/auth/*` – autenticación
- `/api/sync/submit-batch` – sincronización
- `/api/companies/*`, `/api/branches/*`, `/api/products/*`
- `/api/fel/send` – envío FEL
- `/api/reports/*` – reportes

Características:

- Valida `external_id` para idempotencia.
- Registra auditoría.
- Expone servicios internos para procesadores.

---

## 4.4 **Processors – Azure Functions**

Colas:

- sales-queue
- inventory-queue
- fel-queue
- sync-results

Funciones:

1. Validación
2. Persistencia en Azure SQL
3. Certificación FEL
4. Generación de PDF/XML
5. Publicación de resultados
6. Reintentos y DLQ

---

## 4.5 **Azure SQL + Blob + Key Vault**

**Azure SQL**

- Base de datos centralizada
- Esquema normalizado
- Stored procedures para reconciliación

**Blob Storage**

- PDFs FEL
- XML FEL
- Adjuntos (compras, pagos, proveedores, bancos)

**Key Vault**

- Certificados FEL
- Tokens de certificador
- Cadenas de conexión DB

---

# 5. **Diseño de Sincronización (Detalle Técnico)**

## 5.1 Principios

1. **Idempotencia**
    
    Cada venta, compra, transferencia, etc. se genera con `external_id` (GUID).
    
    Azure SQL valida duplicados automáticamente.
    
2. **Batching**
    
    Agent envía:
    
- 100 registros
- o hasta 5 MB
- o cada 10 segundos
    
    *Lo primero que ocurra.*
    
1. **Estado por fila**
- PENDING
- SENT
- PROCESSING
- SYNCED
- FAILED
1. **Conflictos**
    
    Reglas:
    
- Precios → prevalece servidor central
- Inventario → reconciliación FIFO automática
- Clientes → merge por NIT

---

## 5.2 Flujo Offline → Nube

1. POS crea venta local
2. Agent detecta venta sin sincronizar
3. Envía lote → Service Bus
4. Azure Function lo valida
5. Persiste en Azure SQL
6. Si es FEL → se manda a certificación
7. Se genera PDF/XML y se guarda
8. Agent recibe `sync_result`
9. Actualiza venta local como SYNCED

---

# 6. **Flujo FEL (Detallado)**

### Modo A – Certificación desde la sucursal (si hay internet)

- Agent → Certificador FEL → UUID
- Guarda PDF/XML en local
- Se envía copia a Azure

### Modo B – Certificación centralizada (recomendado)

- Agent → Azure
- Azure Function → FEL
- Blob guarda PDF/XML
- Agent recibe estado

### Contingencia FEL

Si FEL no responde:

- Se marca PENDING_FEL
- Reintentos automáticos
- En caso extremo DLQ para revisión manual

---

# 7. **Seguridad del Sistema**

- JWT + Refresh Tokens
- Claims por rol y sucursal
- Cifrado de claves con Key Vault
- Logs encriptados para auditoría
- TLS 1.2+
- Validación de origen (POS autorizado)

---

# 8. **Despliegue y CI/CD**

**GitHub Actions**

- Build
- Tests
- Deploy a Azure App Service
- Deploy Functions
- Migration Runner SQL
- Versionamiento automático

---

# 9. **Diagramas Recomendados para este Módulo**

| Diagrama | Propósito |
| --- | --- |
| Arquitectura lógica | Vista general de módulos |
| Arquitectura física | Infraestructura Azure |
| Componentes | POS, Agent, API, Functions |
| Despliegue | App Service, Service Bus, BD |
| Secuencia de sincronización | Offline → Cloud |
| Flujo FEL | Certificación |
| Colas de mensajes | Comunicación asíncrona |