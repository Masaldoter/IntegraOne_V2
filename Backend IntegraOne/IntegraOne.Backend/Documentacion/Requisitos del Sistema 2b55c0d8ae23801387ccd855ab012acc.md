# Requisitos del Sistema

Version 2.0

Fecha: 29-11-2025

Autor: Aldo Mamfredo Yax Gutiérrez

- Requisitos Funcionales
    - **Gestión de Empresas**
        - El sistema debe permitir registrar empresas de tipo **Individual** o **Sociedad Anónima**.
        - Para empresas tipo **Individual**, cada sucursal puede facturar con un **NIT diferente**.
        - Para empresas tipo **Sociedad Anónima (S.A.)**, todas las sucursales deben facturar con **el mismo NIT general**.
        - Debe permitir administrar:
            - Razón social
            - Nombre comercial
            - Afiliación IVA
            - Régimen fiscal
            - Dirección fiscal
            - Configuración general de FEL (certificador, llaves, API keys, URL endpoints)
        - Configuración de **certificador FEL** por empresa o por sucursal.
        - Administración de **series de documentos tributarios** por empresa.
        - **Criterio de aceptación:** creación/edición de empresa con todos los campos y visualización correcta en el panel administrativo.
    
    ---
    
    - **Gestión de Sucursales**
        - Crear, editar y desactivar sucursales asociadas a una empresa.
        - Asignar **Código de Establecimiento FEL** por sucursal.
        - Configurar **series de facturación** independientes por sucursal.
        - Manejar **almacenes / bodegas** por sucursal.
        - Gestión de **usuarios, roles y permisos** por sucursal.
        - Configuración independiente de:
            - POS
            - Impresoras
            - Caja/turnos
            - Parámetros de inventario
            - Monedas y tipos de cambio (opcional)
        - **Criterio de aceptación:** crear sucursal y verificar que series, establecimientos y parámetros específicos se aplican en ventas/inventario.
    
    ---
    
    - **Facturación (FEL)**
        - Facturación electrónica certificada FEL en **tiempo real**.
        - Soporte de documentos tributarios:
            - Factura
            - Factura Cambiaria
            - Nota de Crédito
            - Nota de Débito
            - Factura en Moneda Extranjera (opcional)
        - Validación del **NIT del cliente** mediante conexión con SAT.
        - Facturación por sucursal según el **NIT asignado**.
        - Manejo de productos:
            - Gravados (IVA)
            - Exentos
            - Servicios
            - Combos / paquetes (opcional)
        - Funcionalidades de documentos: reimpresión, reenvío por email, descarga PDF/XML.
        - **Anulación** de documentos conforme a políticas SAT y registro de motivos.
        - **Facturación en contingencia**:
            - Emisión de documentos temporales sin conexión a SAT.
            - Cola de sincronización automática al reestablecer internet.
            - Validación posterior con el certificador.
        - Numeración automática conforme a las reglas SAT.
        - Registro de rechazo de documentos y logs del certificador.
        - **Criterio de aceptación:** emitir factura online y en modo offline; certificación y almacenamiento de PDF/XML en ambos casos cuando aplique.
    
    ---
    
    - **Módulo Offline / Sin Conexión**
        1. El POS debe continuar funcionando sin conexión a internet.
        2. Almacenar temporalmente:
            - Ventas
            - Inventarios movidos
            - Cierres de caja
        3. Mecanismo de **sincronización automática** cuando regrese la conexión.
        4. Alertas sobre inconsistencias entre modo online/offline.
        5. Facturación en modo offline con impresión local y posterior sincronización.
        
        **Criterio de aceptación:** realizar ventas en modo offline y sincronizar 100% de transacciones sin pérdida de datos ni duplicados.
        
    
    ---
    
    - **Inventario Multisucursal**
        - Control de existencias por sucursal y bodega.
        - Kardex automático (entradas, salidas, ajustes, transferencias).
        - Múltiples unidades de medida (UM).
        - Transferencias entre sucursales con estados:
            - Enviada
            - En tránsito
            - Recibida
            - Rechazada
        - Métodos de costo:
            - FIFO (obligatorio)
            - Costo promedio ponderado (opcional)
        - Gestión de:
            - Categorías
            - Marcas
            - Almacenes secundarios
            - Lotes y fechas de vencimiento (opcional)
            - Validación de aplicación de promociones y descuentos sobre el inventario/precio.
        - **Criterio de aceptación:** registrar transferencias entre sucursales y consultar kardex actualizado con costo según método seleccionado.
    
    ---
    
    - **Punto de Venta (POS)**
        - Registro rápido de ventas con interfaz optimizada.
        - Manejo de:
            - Cajas
            - Arqueos
            - Turnos
            - Cajeros múltiples
        - Métodos de pago:
            - Efectivo
            - Tarjeta
            - Crédito
            - Otros métodos (transferencia, cheque, Pago Múltiple, Múltiples tarjetas, Múltiples Cheques, Múltiples Transferencias)
        - Cierre de caja con:
            - Resumen de ventas
            - Diferencias
            - Total por método de pago
        - Integración con impresoras térmicas.
        - Módulo para cotizaciones y órdenes de trabajo (opcional).
        - Soporte para **multidivisa** (opcional).
        - **Criterio de aceptación:** proceso de venta completo con selección de método de pago, impresión y cierre de caja funcional.
    
    ---
    
    - **Compras**
        - ReRegistro de facturas de proveedores y recepción de mercancía.
        - Ingreso automático de inventario desde la compra.
        - Actualización de costos según configuración (FIFO).
        - Cuentas por pagar:
            - Saldo
            - Plazos
            - Créditos / pagos parciales
        - Registro de gastos no inventariables y asociación contable.
        - **Criterio de aceptación:** registrar factura de compra, actualizar inventario y generar asiento/registro de cuentas por pagar.
    
    ---
    
    - **Clientes y Proveedores**
        - Registro, búsqueda, edición y desactivación.
        - Validación de NIT y CUI en el caso de clientes.
        - Estado de cuenta:
            - Deudas
            - Créditos
            - Transacciones históricas
        - Historial completo de compras y ventas.
        
        **Criterio de aceptación:** consultar estado de cuenta de un cliente con detalle de transacciones y saldos.
        
    
    ---
    
    - **Usuarios, Roles y Seguridad**
        - Gestión de usuarios por empresa y por sucursal.
        - Perfiles predefinidos:
            - Administrador
            - Cajero
            - Bodeguero
            - Contador
            - Supervisor
            - Invitado
        - Permisos granulados por:
            - Módulo
            - Acción (crear, editar, ver, eliminar)
        - Seguridad:
            - JWT Tokens
            - Sesiones seguras
            - Logs de actividad (auditoría completa)
            - Doble autenticación (opcional)
        
        **Criterio de aceptación:** creación de roles con permisos distintos y verificación de acceso correcto a módulos.
        
    
    ---
    
    - **Reportes**
        - Reportes fiscales SAT:
            - IVA
            - ISR
            - Ventas FEL
            - Documentos anulados
        - Reportes de ventas:
            - Por sucursal
            - Por producto
            - Por usuario
            - Por método de pago
        - Reportes de inventario:
            - Inventario valorizado
            - Kardex
            - Existencias mínimas / alertas
        - Reportes contables y financieros.
- Requisitos No Funcionales
    - **Performance**
        - Respuesta del POS en menos de **150 ms** por acción.
        - Capacidad de procesar cientos de facturas por hora por sucursal.
        - Manejo eficiente de inventario y kardex en tiempo real.
    - **Escalabilidad**
        - Soporte para múltiples empresas y cientos de sucursales.
        - Balanceo horizontal para API y backend.
        - Arquitectura basada en microservicios o modular (dependiendo del diseño).
    - **Seguridad**
        
        JWT con expiración configurable.
        
        - Cifrado de contraseñas con bcrypt.
        - HTTPS obligatorio.
        - Protección contra:
            - SQL Injection
            - XSS
            - CSRF
            - Token hijacking
    - **Disponibilidad**
        - Disponibilidad objetivo: **99.5%** o más.
        - Soporte de failover con bases de datos replicadas (opcional).
        - Funcionamiento offline garantizado para POS.
    - **Mantenimiento**
        - Logs centralizados y monitoreo (App Insights / Elastic / Prometheus).
        - Actualizaciones planificadas y soporte para versiones de API.
        - Backups automáticos con retención configurable y plan de recuperación (RTO/RPO).
    - **Usabilidad**
        - Interfaz moderna, accesible y responsiva.
        - Modo oscuro opcional.
        - Atajos de teclado y flujo optimizado para operaciones frecuentes del POS.
        - Documentación de usuario y ayudas en la interfaz (tooltips).
    - Criterios de aceptación generales
        - Integridad: no se permiten duplicados tras sincronización (uso de `external_id`/UUID por transacción).
        - Idempotencia: mensajes y lotes son procesables sin duplicar registros en la DB central.
        - Reconciliación: las diferencias entre sucursal y central deben ser detectables y reportables.
        - Seguridad: todas las credenciales y certificados deben estar guardados y rotados según política.
        - Rendimiento: el POS debe cumplir los tiempos de respuesta definidos en ambientes de prueba representativos.
    - Notas operativas y recomendaciones
        1. **SQL Server local:** usar SQL Server Express/LocalDB en sucursales y Azure SQL en la nube.
        2. **Sincronización:** implementar un *agent* local que envíe lotes a Azure Service Bus o API con reintentos y manejo de dead-letter.
        3. **FEL:** almacenar certificados en Key Vault; permitir certificación local (cuando posible) o centralizada. Registrar siempre PDF/XML en Blob Storage.
        4. **Idempotencia:** usar UUIDs para ventas, compras y documentos para evitar duplicados en sincronización.
        5. **Backups:** programar backups locales y subir copia segura a la nube periódicamente.
        6. **Pruebas:** testear escenarios: caída de internet, errores FEL, conflictos de inventario y recuperación tras sincronización.
        7. **Operaciones:** crear SOP (procedimientos operativos) para contingencia (pérdida de dato, rechazo FEL, conciliación).