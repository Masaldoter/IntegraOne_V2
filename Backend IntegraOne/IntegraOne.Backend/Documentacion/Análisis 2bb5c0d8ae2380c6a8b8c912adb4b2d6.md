# Análisis

### Casos de Uso / Flujos del Usuario

## Análisis del Problema

Las empresas con múltiples sucursales enfrentan dificultades para mantener información sincronizada entre ventas, inventarios, facturación y operaciones internas. Además, la obligatoriedad de la Facturación Electrónica FEL en Guatemala exige sistemas robustos, con validación en tiempo real y capacidad de operar sin internet.

### Problemas identificados:

- Falta de sincronización de inventarios y ventas entre sucursales.
- Pérdida de funcionalidad durante fallos de internet (POS no puede aplicar ventas).
- Dependencia total del certificador FEL sin modo contingencia.
- Falta de auditoría y trazabilidad por usuario y sucursal.
- Sistemas fragmentados: inventario, POS, contabilidad y compras por separado.
- Escasa capacidad para operar en modo multipaís o multiempresa.
- Infraestructura débil y sin tolerancia a fallos.

### Solución propuesta: IntegraOne 2.0

Sistema POS + ERP ligero + Gestión Multisucursal con Arquitectura Híbrida (Local + Nube), sincronización automática, inventario centralizado, facturación electrónica FEL y trabajo offline.

## Stakeholders (Interesados)

| Interesado | Descripción |
| --- | --- |
| **Administrador General** | Superusuario encargado de toda la empresa/multiempresa. |
| **Gerente de Sucursal** | Administra operaciones en sucursal (inventario, usuarios, ventas). |
| **Cajero / Vendedor** | Opera el punto de venta, genera FEL. |
| **Bodeguero** | Maneja inventario, traslados, ajustes y recepciones. |
| **Contador** | Ve reportes fiscales SAT, estados financieros, auditorías. |
| **Proveedor de Certificación FEL** | SAT, Infile, DIGIFACT, etc. |
| **Cliente Final** | Recibe facturas y comprobantes FEL. |
| **Administrador de Infraestructura / IT** | Manejo de despliegues, sincronización y servidores. |

## Modelo del Dominio (Entidades Principales)

- **Empresa**
- **Sucursal**
- **Usuarios / Roles / Permisos**
- **Caja / Turnos**
- **Inventario / Productos**
- **Existencias por Bodega**
- **Compras**
- **Transferencias**
- **Clientes / Proveedores**
- **Documentos FEL**
- **Facturas Offline (pendientes de certificar)**
- **Kardex**
- **Configuración FEL**
- **Sincronización Local ↔ Nube**

## **Descripción del Modelo Conceptual (Relaciones)**

**Empresa**

- Tiene varias **Sucursales**
- Tiene configuración FEL base
- Tiene configuración general de series

**Sucursal**

- Tiene su propio **inventario**
- Tiene **bodegas**
- Tiene **usuarios asignados**
- Tiene **cajas** y **turnos**
- Tiene configuración FEL independiente (solo si es Individual)

**Producto**

- Tiene múltiples unidades de medida
- Tiene movimiento en **Kardex**
- Pertenece a una bodega/sucursal

**Factura**

- Relacionada con:
    - Usuario
    - Cliente
    - Serie FEL
    - Sucursal

**POS Local**

- Guarda:
    - Ventas offline
    - Inventario temporal
    - Cierres de caja

**API Nube**

- Centraliza:
    - Sincronización
    - Certificación FEL
    - Reportería
    - Inventario global
    - Configuración empresa/sucursal

## **Casos de Uso Principales**

## **UC01 – Registrar Empresa**

Descripción: El administrador crea una empresa Individual o Sociedad Anónima.

Actor: Administrador General.

## **UC02 – Configurar Sucursal**

Incluye series, bodegas, POS, impresoras, código FEL.

Actor: Administrador / Gerente.

## **UC03 – Registrar Usuario**

Asignación de rol y permisos por sucursal.

## **UC04 – Iniciar Turno de Caja**

Apertura de caja, fondo, usuario.

## **UC05 – Facturar FEL**

Proceso:

1. Registrar artículos
2. Validar existencias
3. Enviar al certificador
4. Descargar PDF/XML

## **UC06 – Facturación en Modo Offline**

- Guardar venta localmente
- Generar factura temporal
- Impresión local
- Sincronización posterior

## **UC07 – Sincronizar POS Local ↔ API**

Bidireccional:

- Ventas
- Ajustes
- Inventario
- Cierres
- Clientes

## **UC08 – Registrar Compra**

Actualización automática de inventario.

## **UC09 – Transferencia de Inventario entre Sucursales**

Estados: Enviada → En tránsito → Recibida / Rechazada.

## **UC10 – Cierre de Caja**

Resumen por método de pago, diferencias y total de ventas.

## **UC11 – Reportes Fiscales SAT**

IVA, ISR, FEL.

## **UC12 – Anulación de Documento**

Validación SAT, registro de bitácora.

## **UC13 – Gestión de Clientes**

Crear, editar, buscar, validar NIT/ DPI.

## **UC14 – Auditoría**

Registro de acciones críticas por usuario, IP y sucursal.

## **Procesos Críticos**

## **Facturación FEL**

- Integración en tiempo real
- Manejo de rechazo
- Reintentos
- Control de numeración
- Logs de certificador

## **Modo Offline**

Componentes locales:

- BD local SQL Express / SQLite
- Módulo de ventas
- Sincronización cuando regrese internet

## **Sincronización Automática**

El sistema compara:

- Versiones de inventario
- Ventas locales pendientes
    
    -Último estado sincronizado
    
- Conflictos (resolver en nube)

## **Inventario Multisucursal**

- Kardex automático
- Existencias por sucursal
- Transferencias con tracking

## **Cajas y Turnos**

- Manejo de arqueos
- Validación de turnos abiertos
- Cierre seguro

## Riesgos del Proyecto

| Riesgo | Impacto | Mitigación |
| --- | --- | --- |
| Caída de internet | Alto | POS offline |
| Rechazo FEL | Alto | Reintentos + logs |
| Duplicación de inventario | Medio | Reglas de sincronización |
| Caída del servidor en nube | Alto | Azure SQL + replicación |
| Descuadre de caja | Medio | Validaciones al cierre |
| Pérdida de datos locales | Medio | Backups locales diarios |

## Análisis Tecnológico

- **API**: C# NET
- **Frontend/POS**: Flutter
- **BD Local POS**: SQL Server Express o SQLite
- **BD Central**: SQL Server Azure
- **Infraestructura**: Azure App Service + Azure Storage
- **Mensajería** (opcional): Azure Service Bus
- **Sincronización**: API REST + colas + jobs programados
- **Seguridad**: JWT + HTTPS + CORS + bcrypt

## Análisis de Integridad / Consistencia

- Transacciones ACID en compras, facturación y transferencias
- Control de series correlativas FEL
- Auditoría por usuario/sucursal
- Kardex 100% automático
- Control de concurrencia optimista/pesimista
- Replicación en nube según configuración

## Conclusión del Análisis

IntegraOne 2.0 requiere una arquitectura **híbrida, robusta y escalable** que permita:

- Multiempresa y multisucursal
- Inventario centralizado
- Operación local sin internet
- Sincronización automática
- Facturación FEL en tiempo real y contingencia
- Seguridad corporativa
- Escalabilidad hacia cientos de sucursales
- Migración directa a Azure

El análisis valida que la solución propuesta es viable, escalable y alineada con los requerimientos legales y operativos de Guatemala.