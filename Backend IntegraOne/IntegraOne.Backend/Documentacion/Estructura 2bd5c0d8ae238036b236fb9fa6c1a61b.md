# Estructura

![image.png](image%203.png)

# 🧩 **Arquitectura del Backend – IntegraOne 2.0**

El backend está desarrollado con **ASP.NET Core (.NET 8/9/10)** utilizando **Clean Architecture + DDD** para garantizar escalabilidad, mantenibilidad y desac acoplamiento.

---

# ✅ **1. Plantillas utilizadas**

### **1. API (Presentación)**

**✔ ASP.NET Core Web API**

Se usa para:

- Exponer endpoints REST
- Autenticación JWT
- Swagger / OpenAPI
- Middlewares
- Cors
- Integraciones externas

---

### **2. Lógica, dominio y acceso a datos**

**✔ Class Library (.NET)**

Proyectos independientes para desacoplar:

- Domain
- Application
- Infrastructure
- Shared

---

# ✅ **2. Estructura de la solución**

La solución se llama:

```
IntegraOne.Backend

```

Dentro contiene los siguientes proyectos:

---

## **📌 1. IntegraOne.API**

**Tipo:** ASP.NET Core Web API

**Responsabilidades:**

- Controladores
- Endpoints REST
- Autenticación (JWT)
- Swagger / OpenAPI
- Middlewares
- Versionamiento
- Integraciones externas

---

## **📌 2. IntegraOne.Application**

**Tipo:** Class Library

**Responsabilidades:**

- Casos de uso (Use Cases)
- Reglas de negocio
- DTOs
- Servicios
- Validaciones (FluentValidation)
- Handlers (MediatR)
- Mapeos (AutoMapper)

---

## **📌 3. IntegraOne.Domain**

**Tipo:** Class Library

**Responsabilidades:**

- Entidades
- Value Objects
- Enumeraciones
- Eventos de dominio
- Interfaces base

> No tiene lógica de infraestructura ni librerías externas.
> 

---

## **📌 4. IntegraOne.Infrastructure**

**Tipo:** Class Library

**Responsabilidades:**

- EF Core (DbContext, migraciones, configuración)
- Repositorios
- Implementaciones de interfaces
- Conexión a SQL Server
- Integraciones externas (SAT, FEL, correo, S3, Azure Storage)
- Caché (Redis si aplica)

---

## **📌 5. IntegraOne.Shared** *(opcional recomendado)*

**Tipo:** Class Library

**Responsabilidades:**

- Helpers
- Extensiones
- Constantes
- Tipos compartidos entre capas

---

## **📌 6. IntegraOne.Tests**

**Tipo:** xUnit / NUnit

**Responsabilidades:**

- Pruebas unitarias
- Pruebas de integración de API e infraestructura

---

# 🎯 **3. Dependencias entre proyectos**

Tu backend debe tener solo estas dependencias:

| Proyecto | Depende de |
| --- | --- |
| **Domain** | Nada |
| **Application** | Domain, Shared |
| **Infrastructure** | Application, Domain, Shared |
| **API** | Application, Infrastructure, Shared |
| **Tests** | Domain, Application, Infrastructure, API |

Esto evita acoplamiento circular.

---

# 📦 **4. Librerías iniciales instaladas**

### **API**

```
Microsoft.AspNetCore.Authentication.JwtBearer
Swashbuckle.AspNetCore
Microsoft.AspNetCore.OpenApi

```

### **Application**

```
MediatR
FluentValidation
AutoMapper

```

### **Infrastructure**

```
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools
AutoMapper.Extensions.Microsoft.DependencyInjection
Dapper (opcional)
Hangfire (opcional)

```

### **Shared**

```
System.Text.Json

```

---

# 🧱 **5. Árbol de carpetas**

```
/src
   /IntegraOne.API
   /IntegraOne.Application
   /IntegraOne.Domain
   /IntegraOne.Infrastructure
   /IntegraOne.Shared
/tests
   /IntegraOne.Tests

```

# **Crear estructura de carpetas internas**

En cada proyecto debes crear estas carpetas:

---

## 📌 **IntegraOne.API**

```
Controllers/
Middlewares/
Extensions/
Filters/
Mappings/

```

---

## 📌 **IntegraOne.Application**

```
Interfaces/
DTOs/
Features/
    Ventas/
    Inventario/
    Compras/
    Contabilidad/
    RRHH/
    Sucursales/
Validators/

```

---

## 📌 **IntegraOne.Domain**

```
Entities/
Enums/
ValueObjects/
Events/

```

---

## 📌 **IntegraOne.Infrastructure**

```
Persistence/
Repositories/
External/
Services/
Mappings/

```

# **Conectar tu Base de Datos (EF Core)**

Crearás:

- `ApplicationDbContext`
- Configuración de entidades
- Conexión a SQL Server en el appsettings.json

# **Definir los primeros módulos de tu ERP**

Como es multisucursal, ERP completo, empezamos así:

### 📌 Módulos raíz

1. **Autenticación / Usuarios / Roles**
2. **Sucursales**
3. **Inventario**
4. **Compras**
5. **Ventas**
6. **Clientes**
7. **Contabilidad**
8. **RRHH**
9. **Reportes**
10. **Configuraciones**