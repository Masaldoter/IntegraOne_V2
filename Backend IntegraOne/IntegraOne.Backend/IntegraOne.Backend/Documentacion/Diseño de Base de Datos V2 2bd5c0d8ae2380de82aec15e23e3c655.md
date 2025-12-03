# Diseño de Base de Datos V2

**Diseño de Base de Datos — IntegraOne (Enterprise, Multi-branch, Offline-first)**

Este diseño cubre:

- Gestión de empresas y sucursales (con NIT por sucursal si empresa es Individual).
- POS offline (sales, sale_lines, payments, cash_registers, shifts, cash_closures).
- Inventario multisucursal y kardex (inventory, inventory_movement, transfers).
- Compras (purchase, purchase_lines) y recepción.
- Clientes / Proveedores (customer, supplier) con búsqueda por NIT/CUI e inserción provisional.
- FEL (fel_document) con rutas a Blob Storage.
- Sincronización local → cloud (sync_queue).
- Gestión de archivos/adjuntos (file_attachment).
- Usuarios, roles y permisos.
- Contabilidad completa: chart_of_accounts, journal_entry, journal_line, tax_rates, fiscal_period.
- Auditoría y logs.
- Soporte para lotes, fechas de vencimiento, múltiples UoM, reservas, empleados y nómina básica (empleado, job_position).
- Idempotencia mediante external_id (GUID) en entidades sincronizadas.

---

# 2) DDL completo (English table/column names — SQL Server / Azure SQL)

Copia y ejecuta en tu instancia (ajusta schema/permissions). Está pensado para `dbo`.

```sql
/* INTEGRAONE - ENTERPRISE SCHEMA (SQL Server / Azure SQL) */
/* Run in order. Adjust types/lengths if needed. */

/* ----------------- COMPANIES & BRANCHES ----------------- */
CREATE TABLE dbo.company (
  company_id INT IDENTITY PRIMARY KEY,
  legal_name NVARCHAR(250) NOT NULL,
  trade_name NVARCHAR(250) NULL,
  company_type NVARCHAR(50) NOT NULL, -- INDIVIDUAL, SA, etc.
  nit NVARCHAR(50) NULL,
  tax_regime NVARCHAR(100) NULL,
  vat_affiliated BIT DEFAULT 0,
  address NVARCHAR(400) NULL,
  phone NVARCHAR(50) NULL,
  email NVARCHAR(200) NULL,
  fel_config JSON NULL, -- JSON with certifier config (optional)
  created_at DATETIME2 DEFAULT SYSUTCDATETIME(),
  updated_at DATETIME2 NULL
);

CREATE TABLE dbo.branch (
  branch_id INT IDENTITY PRIMARY KEY,
  company_id INT NOT NULL REFERENCES dbo.company(company_id),
  name NVARCHAR(200) NOT NULL,
  establishment_code_fel NVARCHAR(50) NULL,
  nit_override NVARCHAR(50) NULL, -- used if company_type = INDIVIDUAL and branch has its own NIT
  timezone NVARCHAR(50) NULL,
  address NVARCHAR(400) NULL,
  currency NVARCHAR(10) DEFAULT 'GTQ',
  is_active BIT DEFAULT 1,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- USERS, ROLES, PERMISSIONS ----------------- */
CREATE TABLE dbo.role (
  role_id INT IDENTITY PRIMARY KEY,
  code NVARCHAR(50) NOT NULL,
  name NVARCHAR(100) NOT NULL,
  permissions NVARCHAR(MAX) NULL -- JSON: {module: [actions]}
);

CREATE TABLE dbo.user_account (
  user_id INT IDENTITY PRIMARY KEY,
  company_id INT NULL REFERENCES dbo.company(company_id),
  branch_id INT NULL REFERENCES dbo.branch(branch_id),
  username NVARCHAR(150) NOT NULL UNIQUE,
  password_hash NVARCHAR(256) NOT NULL,
  full_name NVARCHAR(250) NULL,
  email NVARCHAR(200) NULL,
  phone NVARCHAR(50) NULL,
  role_id INT NULL REFERENCES dbo.role(role_id),
  is_active BIT DEFAULT 1,
  last_login DATETIME2 NULL,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- CUSTOMERS & SUPPLIERS ----------------- */
CREATE TABLE dbo.customer (
  customer_id BIGINT IDENTITY PRIMARY KEY,
  company_id INT NULL REFERENCES dbo.company(company_id),
  nit NVARCHAR(50) NULL,
  cui NVARCHAR(50) NULL,
  name NVARCHAR(250) NOT NULL,
  address NVARCHAR(400) NULL,
  phone NVARCHAR(50) NULL,
  email NVARCHAR(200) NULL,
  is_provisional BIT DEFAULT 0,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME(),
  updated_at DATETIME2 NULL
);
CREATE INDEX IDX_customer_nit ON dbo.customer(nit);
CREATE INDEX IDX_customer_cui ON dbo.customer(cui);

CREATE TABLE dbo.supplier (
  supplier_id BIGINT IDENTITY PRIMARY KEY,
  company_id INT NULL REFERENCES dbo.company(company_id),
  name NVARCHAR(250) NOT NULL,
  tax_id NVARCHAR(50) NULL,
  contact_name NVARCHAR(200) NULL,
  phone NVARCHAR(50) NULL,
  email NVARCHAR(200) NULL,
  address NVARCHAR(400) NULL,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- CATALOG: PRODUCTS, CATEGORIES, BRANDS ----------------- */
CREATE TABLE dbo.category (
  category_id INT IDENTITY PRIMARY KEY,
  company_id INT NULL,
  name NVARCHAR(150) NOT NULL,
  description NVARCHAR(MAX) NULL,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.brand (
  brand_id INT IDENTITY PRIMARY KEY,
  name NVARCHAR(150) NOT NULL,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.product (
  product_id INT IDENTITY PRIMARY KEY,
  company_id INT NULL,
  sku NVARCHAR(100) NULL,
  barcode NVARCHAR(100) NULL,
  name NVARCHAR(300) NOT NULL,
  category_id INT NULL REFERENCES dbo.category(category_id),
  brand_id INT NULL REFERENCES dbo.brand(brand_id),
  description NVARCHAR(MAX) NULL,
  tax_type NVARCHAR(50) NOT NULL, -- TAXABLE, EXEMPT, SERVICE
  default_cost DECIMAL(18,4) NULL,
  default_price DECIMAL(18,4) NULL,
  uom NVARCHAR(50) NULL,
  has_lot_tracking BIT DEFAULT 0,
  has_expiry_date BIT DEFAULT 0,
  is_active BIT DEFAULT 1,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- WAREHOUSES & INVENTORY ----------------- */
CREATE TABLE dbo.warehouse (
  warehouse_id INT IDENTITY PRIMARY KEY,
  branch_id INT NOT NULL REFERENCES dbo.branch(branch_id),
  company_id INT NULL,
  code NVARCHAR(50) NULL,
  name NVARCHAR(200) NOT NULL,
  is_default BIT DEFAULT 0,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.inventory (
  inventory_id BIGINT IDENTITY PRIMARY KEY,
  product_id INT NOT NULL REFERENCES dbo.product(product_id),
  warehouse_id INT NOT NULL REFERENCES dbo.warehouse(warehouse_id),
  available_qty DECIMAL(18,4) DEFAULT 0,
  reserved_qty DECIMAL(18,4) DEFAULT 0,
  last_cost DECIMAL(18,4) DEFAULT 0,
  snapshot_at DATETIME2 DEFAULT SYSUTCDATETIME(),
  CONSTRAINT UQ_inventory_product_warehouse UNIQUE (product_id, warehouse_id)
);

CREATE TABLE dbo.lot (
  lot_id BIGINT IDENTITY PRIMARY KEY,
  product_id INT NOT NULL REFERENCES dbo.product(product_id),
  lot_code NVARCHAR(100) NULL,
  manufacture_date DATE NULL,
  expiry_date DATE NULL,
  quantity DECIMAL(18,4) DEFAULT 0,
  warehouse_id INT NOT NULL REFERENCES dbo.warehouse(warehouse_id)
);

CREATE TABLE dbo.inventory_movement (
  movement_id BIGINT IDENTITY PRIMARY KEY,
  external_ref NVARCHAR(100) NULL, -- external id from POS/batch
  product_id INT NOT NULL REFERENCES dbo.product(product_id),
  warehouse_id INT NOT NULL REFERENCES dbo.warehouse(warehouse_id),
  lot_id BIGINT NULL REFERENCES dbo.lot(lot_id),
  movement_type NVARCHAR(50) NOT NULL, -- IN, OUT, ADJUST, TRANSFER_OUT, TRANSFER_IN
  reference NVARCHAR(200) NULL, -- sale external_id, purchase external_id, transfer id
  quantity DECIMAL(18,4) NOT NULL,
  unit_cost DECIMAL(18,4) NULL,
  created_by INT NULL REFERENCES dbo.user_account(user_id),
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- TRANSFERS ----------------- */
CREATE TABLE dbo.transfer (
  transfer_id BIGINT IDENTITY PRIMARY KEY,
  company_id INT NOT NULL,
  from_warehouse_id INT NOT NULL REFERENCES dbo.warehouse(warehouse_id),
  to_warehouse_id INT NOT NULL REFERENCES dbo.warehouse(warehouse_id),
  status NVARCHAR(50) DEFAULT 'SENT', -- SENT, IN_TRANSIT, RECEIVED, REJECTED
  created_by INT NULL,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.transfer_line (
  transfer_line_id BIGINT IDENTITY PRIMARY KEY,
  transfer_id BIGINT NOT NULL REFERENCES dbo.transfer(transfer_id) ON DELETE CASCADE,
  product_id INT NOT NULL REFERENCES dbo.product(product_id),
  qty DECIMAL(18,4) NOT NULL
);

/* ----------------- PURCHASES ----------------- */
CREATE TABLE dbo.purchase (
  purchase_id BIGINT IDENTITY PRIMARY KEY,
  external_id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
  company_id INT NOT NULL,
  branch_id INT NOT NULL,
  supplier_id BIGINT NULL REFERENCES dbo.supplier(supplier_id),
  doc_number NVARCHAR(100) NULL,
  total DECIMAL(18,4) NOT NULL,
  tax_total DECIMAL(18,4) NULL,
  status NVARCHAR(50) DEFAULT 'RECEIVED',
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.purchase_line (
  purchase_line_id BIGINT IDENTITY PRIMARY KEY,
  purchase_id BIGINT NOT NULL REFERENCES dbo.purchase(purchase_id) ON DELETE CASCADE,
  product_id INT NOT NULL REFERENCES dbo.product(product_id),
  qty DECIMAL(18,4) NOT NULL,
  unit_cost DECIMAL(18,4) NOT NULL,
  lot_id BIGINT NULL
);

/* ----------------- SALES & POS ----------------- */
CREATE TABLE dbo.cash_register (
  cash_register_id INT IDENTITY PRIMARY KEY,
  branch_id INT NOT NULL REFERENCES dbo.branch(branch_id),
  code NVARCHAR(50) NULL,
  name NVARCHAR(150) NOT NULL,
  is_active BIT DEFAULT 1,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.shift (
  shift_id BIGINT IDENTITY PRIMARY KEY,
  cash_register_id INT NOT NULL REFERENCES dbo.cash_register(cash_register_id),
  opened_by INT NULL REFERENCES dbo.user_account(user_id),
  opened_at DATETIME2 DEFAULT SYSUTCDATETIME(),
  closed_by INT NULL REFERENCES dbo.user_account(user_id),
  closed_at DATETIME2 NULL,
  opening_amount DECIMAL(18,4) DEFAULT 0,
  closing_amount DECIMAL(18,4) NULL,
  status NVARCHAR(50) DEFAULT 'OPEN' -- OPEN, CLOSED
);

CREATE TABLE dbo.sale (
  sale_id BIGINT IDENTITY PRIMARY KEY,
  external_id UNIQUEIDENTIFIER NOT NULL, -- GUID from POS
  company_id INT NOT NULL REFERENCES dbo.company(company_id),
  branch_id INT NOT NULL REFERENCES dbo.branch(branch_id),
  warehouse_id INT NULL REFERENCES dbo.warehouse(warehouse_id),
  cash_register_id INT NULL REFERENCES dbo.cash_register(cash_register_id),
  shift_id BIGINT NULL REFERENCES dbo.shift(shift_id),
  user_id INT NULL REFERENCES dbo.user_account(user_id),
  customer_id BIGINT NULL REFERENCES dbo.customer(customer_id),
  total DECIMAL(18,4) NOT NULL,
  tax_total DECIMAL(18,4) NULL,
  status NVARCHAR(50) NOT NULL DEFAULT 'PENDING', -- PENDING, COMPLETED, ANNULLED
  is_synced BIT DEFAULT 0,
  synced_at DATETIME2 NULL,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME(),
  notes NVARCHAR(MAX) NULL
);
CREATE INDEX IDX_sale_external_id ON dbo.sale(external_id);
CREATE INDEX IDX_sale_is_synced ON dbo.sale(is_synced);

CREATE TABLE dbo.sale_line (
  sale_line_id BIGINT IDENTITY PRIMARY KEY,
  sale_id BIGINT NOT NULL REFERENCES dbo.sale(sale_id) ON DELETE CASCADE,
  product_id INT NOT NULL REFERENCES dbo.product(product_id),
  lot_id BIGINT NULL REFERENCES dbo.lot(lot_id),
  qty DECIMAL(18,4) NOT NULL,
  unit_price DECIMAL(18,4) NOT NULL,
  discount DECIMAL(18,4) DEFAULT 0,
  line_total AS (qty * unit_price - ISNULL(discount,0)) PERSISTED
);

CREATE TABLE dbo.sale_payment (
  payment_id BIGINT IDENTITY PRIMARY KEY,
  sale_id BIGINT NOT NULL REFERENCES dbo.sale(sale_id),
  payment_method NVARCHAR(50) NOT NULL, -- CASH, CARD, TRANSFER, CREDIT, OTHER
  amount DECIMAL(18,4) NOT NULL,
  provider_info NVARCHAR(400) NULL,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- FEL DOCUMENTS ----------------- */
CREATE TABLE dbo.fel_document (
  fel_id BIGINT IDENTITY PRIMARY KEY,
  sale_id BIGINT NOT NULL REFERENCES dbo.sale(sale_id) UNIQUE,
  fel_uuid NVARCHAR(150) NULL,
  status_fel NVARCHAR(50) DEFAULT 'PENDING', -- PENDING, SENT, CERTIFIED, REJECTED
  xml_blob_path NVARCHAR(500) NULL,
  pdf_blob_path NVARCHAR(500) NULL,
  response_code NVARCHAR(50) NULL,
  response_message NVARCHAR(MAX) NULL,
  sent_at DATETIME2 NULL,
  received_at DATETIME2 NULL
);

/* ----------------- SYNC QUEUE (LOCAL AGENT) ----------------- */
CREATE TABLE dbo.sync_queue (
  queue_id BIGINT IDENTITY PRIMARY KEY,
  external_batch_id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
  payload_type NVARCHAR(50) NOT NULL, -- SALES_BATCH, INVENTORY_BATCH, FILE_UPLOAD, PURCHASE_BATCH
  payload NVARCHAR(MAX) NOT NULL, -- JSON payload
  attempts INT DEFAULT 0,
  status NVARCHAR(50) DEFAULT 'PENDING', -- PENDING, SENT, PROCESSING, SYNCED, FAILED, DEAD
  created_at DATETIME2 DEFAULT SYSUTCDATETIME(),
  last_attempt_at DATETIME2 NULL,
  response NVARCHAR(MAX) NULL
);
CREATE INDEX IDX_sync_queue_status ON dbo.sync_queue(status);

/* ----------------- FILE ATTACHMENTS ----------------- */
CREATE TABLE dbo.file_attachment (
  file_id BIGINT IDENTITY PRIMARY KEY,
  company_id INT NULL,
  branch_id INT NULL,
  entity_type NVARCHAR(100) NOT NULL, -- SALE, PURCHASE, PRODUCT, OTHER
  entity_id BIGINT NOT NULL,
  blob_path NVARCHAR(1000) NOT NULL, -- e.g. company/{id}/branch/{id}/sales/{external}/receipt.pdf
  file_name NVARCHAR(400) NULL,
  content_type NVARCHAR(200) NULL,
  uploaded_by INT NULL REFERENCES dbo.user_account(user_id),
  uploaded_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- AUDIT LOG ----------------- */
CREATE TABLE dbo.audit_log (
  audit_id BIGINT IDENTITY PRIMARY KEY,
  entity NVARCHAR(100) NULL,
  entity_id BIGINT NULL,
  action NVARCHAR(100) NOT NULL,
  user_id INT NULL,
  branch_id INT NULL,
  details NVARCHAR(MAX) NULL,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- ACCOUNTING / CONTABILIDAD ----------------- */
CREATE TABLE dbo.chart_of_accounts (
  account_id BIGINT IDENTITY PRIMARY KEY,
  company_id INT NULL,
  code NVARCHAR(100) NOT NULL,
  name NVARCHAR(250) NOT NULL,
  account_type NVARCHAR(50) NOT NULL, -- ASSET, LIABILITY, EQUITY, REVENUE, EXPENSE
  parent_account_id BIGINT NULL,
  is_postable BIT DEFAULT 1,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.fiscal_period (
  fiscal_period_id INT IDENTITY PRIMARY KEY,
  company_id INT NULL,
  year INT NOT NULL,
  month INT NOT NULL,
  start_date DATE,
  end_date DATE,
  is_closed BIT DEFAULT 0
);

CREATE TABLE dbo.journal_entry (
  journal_entry_id BIGINT IDENTITY PRIMARY KEY,
  company_id INT NULL,
  branch_id INT NULL,
  external_id UNIQUEIDENTIFIER NULL, -- link to sale/purchase external id if applicable
  date_entry DATETIME2 DEFAULT SYSUTCDATETIME(),
  description NVARCHAR(1000) NULL,
  posted BIT DEFAULT 0,
  posted_at DATETIME2 NULL,
  created_by INT NULL REFERENCES dbo.user_account(user_id),
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.journal_line (
  journal_line_id BIGINT IDENTITY PRIMARY KEY,
  journal_entry_id BIGINT NOT NULL REFERENCES dbo.journal_entry(journal_entry_id) ON DELETE CASCADE,
  account_id BIGINT NOT NULL REFERENCES dbo.chart_of_accounts(account_id),
  debit DECIMAL(18,4) DEFAULT 0,
  credit DECIMAL(18,4) DEFAULT 0,
  description NVARCHAR(1000) NULL
);

/* ----------------- TAXES / RATES ----------------- */
CREATE TABLE dbo.tax_rate (
  tax_rate_id INT IDENTITY PRIMARY KEY,
  code NVARCHAR(50),
  name NVARCHAR(150),
  rate DECIMAL(5,2), -- percent e.g., 12.00
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- EMPLOYEE / HR / PAYROLL (basic) ----------------- */
CREATE TABLE dbo.job_position (
  job_position_id INT IDENTITY PRIMARY KEY,
  company_id INT NULL,
  name NVARCHAR(150),
  description NVARCHAR(MAX) NULL
);

CREATE TABLE dbo.employee (
  employee_id BIGINT IDENTITY PRIMARY KEY,
  company_id INT NULL,
  branch_id INT NULL,
  person_name NVARCHAR(250),
  dpi NVARCHAR(50) NULL,
  phone NVARCHAR(50) NULL,
  email NVARCHAR(200) NULL,
  hire_date DATE NULL,
  job_position_id INT NULL REFERENCES dbo.job_position(job_position_id),
  salary DECIMAL(18,2) NULL,
  is_active BIT DEFAULT 1,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

/* ----------------- AUX / LOOKUPS ----------------- */
CREATE TABLE dbo.setting (
  setting_id INT IDENTITY PRIMARY KEY,
  company_id INT NULL,
  key_name NVARCHAR(200) NOT NULL,
  value NVARCHAR(MAX) NULL,
  created_at DATETIME2 DEFAULT SYSUTCDATETIME()
);

```

---

# 3) Stored Procedures importantes (idempotencia, upsert customer, mark synced)

## a) Insert sale if not exists (idempotency)

```sql
CREATE PROCEDURE dbo.sp_insert_sale_if_not_exists
  @external_id UNIQUEIDENTIFIER,
  @company_id INT,
  @branch_id INT,
  @warehouse_id INT = NULL,
  @cash_register_id INT = NULL,
  @shift_id BIGINT = NULL,
  @user_id INT = NULL,
  @customer_id BIGINT = NULL,
  @total DECIMAL(18,4),
  @tax_total DECIMAL(18,4) = NULL,
  @created_at DATETIME2,
  @result_sale_id BIGINT OUTPUT
AS
BEGIN
  SET NOCOUNT ON;

  SELECT @result_sale_id = sale_id FROM dbo.sale WHERE external_id = @external_id;

  IF @result_sale_id IS NOT NULL
  BEGIN
    RETURN;
  END

  INSERT INTO dbo.sale (external_id, company_id, branch_id, warehouse_id, cash_register_id, shift_id, user_id, customer_id, total, tax_total, status, created_at)
  VALUES (@external_id, @company_id, @branch_id, @warehouse_id, @cash_register_id, @shift_id, @user_id, @customer_id, @total, @tax_total, 'COMPLETED', @created_at);

  SELECT @result_sale_id = SCOPE_IDENTITY();
END
GO

```

## b) Upsert customer by NIT/CUI (search or insert)

```sql
CREATE PROCEDURE dbo.sp_upsert_customer_by_nit
  @nit NVARCHAR(50) = NULL,
  @cui NVARCHAR(50) = NULL,
  @name NVARCHAR(250) = NULL,
  @address NVARCHAR(400) = NULL,
  @company_id INT = NULL,
  @out_customer_id BIGINT OUTPUT
AS
BEGIN
  SET NOCOUNT ON;

  SELECT TOP 1 @out_customer_id = customer_id
  FROM dbo.customer
  WHERE (@nit IS NOT NULL AND nit = @nit) OR (@cui IS NOT NULL AND cui = @cui);

  IF @out_customer_id IS NOT NULL
  BEGIN
    UPDATE dbo.customer
    SET name = COALESCE(@name, name),
        address = COALESCE(@address, address),
        updated_at = SYSUTCDATETIME()
    WHERE customer_id = @out_customer_id;
    RETURN;
  END

  INSERT INTO dbo.customer (company_id, nit, cui, name, address, created_at)
  VALUES (@company_id, @nit, @cui, @name, @address, SYSUTCDATETIME());

  SELECT @out_customer_id = SCOPE_IDENTITY();
END
GO

```

## c) Mark sale as synced and attach FEL uuid

```sql
CREATE PROCEDURE dbo.sp_mark_sale_synced
  @external_id UNIQUEIDENTIFIER,
  @synced_at DATETIME2,
  @fel_uuid NVARCHAR(150) = NULL
AS
BEGIN
  SET NOCOUNT ON;

  UPDATE dbo.sale
  SET is_synced = 1,
      synced_at = @synced_at
  WHERE external_id = @external_id;

  IF @fel_uuid IS NOT NULL
  BEGIN
    INSERT INTO dbo.fel_document (sale_id, fel_uuid, status_fel, received_at)
    SELECT sale_id, @fel_uuid, 'CERTIFIED', @synced_at
    FROM dbo.sale WHERE external_id = @external_id;
  END
END
GO

```

---

# 4) Índices y recomendaciones de performance (español)

- Índices críticos:
    - `sale(external_id)` — idempotency lookups.
    - `sale(is_synced)` — agent polling.
    - `sync_queue(status, created_at)` — fast polling & cleanup.
    - `inventory(product_id, warehouse_id)` — unique constraint + lookups.
    - `customer(nit)`, `customer(cui)` — búsqueda rápida por identificación.
    - `fel_document(status_fel, sent_at)` — para monitoreo FEL.
    - `journal_entry(company_id, date_entry)` — contabilidad consultas.
- Particionado:
    - Para tablas muy grandes (`sale`, `inventory_movement`, `audit_log`, `journal_entry`) particionar por `created_at` (year-month) en Azure SQL.
- Mantenimiento:
    - Purga periódica de `sync_queue` (archivos/dead batches).
    - Archivado de `audit_log` y `inventory_movement` histórico.
- Full-text:
    - Si necesitas búsquedas por texto en productos/descriptions, habilitar full-text index en columnas requeridas.

---

# 5) Búsqueda de cliente por NIT/CUI y manejo offline (español)

Flujo recomendado en POS:

1. Intentar buscar localmente (`customer` table) por NIT o CUI.
2. Si no existe y hay internet, llamar a endpoint central `/api/customers/lookup?nit=xxx`:
    - Backend intenta consultar SAT / servicio externo y retorna datos.
    - Backend llama `sp_upsert_customer_by_nit` para insertar/actualizar.
3. Si no hay internet:
    - Crear cliente provisional local con `is_provisional = 1`.
    - Guardar `external_customer_id` GUID si necesitas correlacion.
4. Al sincronizar, agent mandará clientes nuevos en batches y backend reconciliará (upsert server-side) y devolverá `customer_id` real si procede.

---

# 6) ERD (Mermaid) — pega en Notion en bloque `mermaid` (español debajo)

```mermaid
erDiagram
  COMPANY ||--o{ BRANCH : "has"
  COMPANY ||--o{ USER_ACCOUNT : "has"
  BRANCH ||--o{ WAREHOUSE : "has"
  BRANCH ||--o{ CASH_REGISTER : "operates"
  PRODUCT ||--o{ INVENTORY : "stocked_in"
  WAREHOUSE ||--o{ INVENTORY : "contains"
  SALE ||--o{ SALE_LINE : "contains"
  SALE ||--o{ SALE_PAYMENT : "paid_by"
  SALE ||--|| FEL_DOCUMENT : "has"
  PURCHASE ||--o{ PURCHASE_LINE : "contains"
  TRANSFER ||--o{ TRANSFER_LINE : "contains"
  CUSTOMER ||--o{ SALE : "buys"
  SUPPLIER ||--o{ PURCHASE : "supplies"
  FILE_ATTACHMENT }o--|| SALE : "attached_to"
  FILE_ATTACHMENT }o--|| PURCHASE : "attached_to"
  JOURNAL_ENTRY ||--o{ JOURNAL_LINE : "has"
  CHART_OF_ACCOUNTS ||--o{ JOURNAL_LINE : "used_by"

```

**Descripción (español):** Este ERD resume las relaciones principales: empresas → sucursales → almacenes → inventario; ventas → líneas → pagos; compras y transferencias; contabilidad (asientos y líneas).

# 7) Notas finales / recomendaciones prácticas (español)

- **Naming**: mantén nombres en inglés en DB y en código (models/DTOs). Los títulos/descripciones en Notion pueden ser en español — como aquí.
- **Migrations**: usa EF Core Migrations o Flyway/DbUp para versionado de esquema.
- **Agent**: en sucursal el Agent lee `sync_queue` y tablas como `sale(is_synced=0)` para construir batches; usar `sp_insert_sale_if_not_exists` en el procesador cloud.
- **FEL**: guardar claves en Key Vault; processor centraliza certificación; permitir certificación local configurable.
- **Contabilidad**: cada venta/purchase debe generar asiento contable (`journal_entry`/`journal_line`). Recomiendo implementar un service contable que reciba eventos (sale_completed, purchase_received) y cree los asientos automáticos según reglas por empresa.
- **Pruebas**: testear escenarios offline y de fallos FEL con DLQ y procedimientos de recuperación.
- **Seguridad**: no guardar archivos binarios en DB; usar Blob Storage y SAS para descargas temporales.