# API Backend

# ✅ **1. Qué plantilla utilizar**

### Para tu API:

✔ **ASP.NET Core Web API** → es la capa de presentación de tu backend.

### Para tu dominio, lógica y acceso a datos:

✔ **Class Library (.NET)** (Biblioteca de clases).

---

# ✅ **2. Estructura recomendada de la solución (Clean Architecture + DDD)**

Crea una solución llamada:

```
IntegraOne.Backend

```

Dentro agrega estos proyectos:

---

### **📌 1. IntegraOne.API**

**Tipo:** ASP.NET Core Web API

**Responsabilidad:**

- Endpoints REST
- Autenticación
- Validación
- Versionamiento
- Documentación (Swagger)
- Middlewares
- Integraciones externas (SAT, FEL, bancos)

---

### **📌 2. IntegraOne.Application**

**Tipo:** Biblioteca de clases

**Responsabilidad:**

- Casos de uso
- Reglas de negocio
- DTOs
- Validaciones
- Servicios
- Handlers (MediatR)

---

### **📌 3. IntegraOne.Domain**

**Tipo:** Biblioteca de clases

**Responsabilidad:**

- Entidades
- Value Objects
- Enumeraciones
- Interfaces base
- Eventos de dominio

No contiene lógica de infraestructura.

---

### **📌 4. IntegraOne.Infrastructure**

**Tipo:** Biblioteca de clases

**Responsabilidad:**

- Entidad Framework Core
- Repositorios
- Migraciones
- Acceso a SQL Server
- Servicios externos (FEL, SAT, correo, S3, Azure Storage, etc.)
- Caché (Redis si lo usas)

---

### **📌 5. IntegraOne.Shared** *(opcional pero recomendado)*

**Tipo:** Biblioteca de clases

**Responsabilidad:**

- Utilidades
- Helpers
- Extensiones
- Constantes
- Tipos comunes entre capas

---

## 📌 **6. IntegraOne.Tests**

**Tipo:** MSTest / NUnit / xUnit

**Responsabilidad:**

- Pruebas unitarias y de integración

---

# 🔥 **3. Dependencias entre proyectos (IMPORTANTE)**

### **Domain**

⬇ (no depende de nadie)

### **Application**

→ depende de:

✔ Domain

✔ Shared

### **Infrastructure**

→ depende de:

✔ Application

✔ Domain

✔ Shared

### **API**

→ depende de:

✔ Application

✔ Infrastructure

✔ Shared

---

# 🎯 **4. Librerías necesarias iniciales para tu ERP**

### ✔ **Para la API**

```
Microsoft.AspNetCore.Authentication.JwtBearer
Microsoft.AspNetCore.OpenApi
Swashbuckle.AspNetCore

```

### ✔ **Para Infrastructure**

```
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools
Dapper (opcional)
AutoMapper
Hangfire (para sincronización offline, colas y jobs)
FluentEmail (correo)

```

### ✔ **Para Application**

```
FluentValidation
MediatR
AutoMapper

```

### ✔ **Para Domain**

(no necesitas nada, excepto si usas ValueObjects más complejos)

### ✔ **Para Shared**

(si usas helpers de JSON)

```
System.Text.Json

```

---

# 💡 ¿Por qué dividir el backend así?

✔ Tu sistema es ENORME → necesitas orden

✔ Facilita pruebas unitarias

✔ Facilita escalar a microservicios

✔ Reduce acoplamiento

✔ Mantiene limpia la arquitectura