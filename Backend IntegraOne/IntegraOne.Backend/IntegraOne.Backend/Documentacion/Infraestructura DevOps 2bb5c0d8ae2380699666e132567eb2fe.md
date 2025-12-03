# Infraestructura / DevOps

## **1. Introducción**

Durante la creación del proyecto en **.NET**, se habilitó la opción de soporte para **Docker**.

Esto permite ejecutar la aplicación dentro de contenedores, garantizando un entorno uniforme y fácilmente desplegable tanto en desarrollo como en producción.

---

## **2. Justificación de Uso de Docker**

### **2.1 Portabilidad**

La aplicación se ejecuta igual en cualquier máquina con Docker instalado, sin depender de configuraciones locales de .NET.

### **2.2 Estandarización del Entorno**

El contenedor define todo: versión de .NET, dependencias, variables de entorno, puertos, etc.

Esto asegura que todos los miembros del equipo trabajan bajo el mismo entorno.

### **2.3 Facilidad de Despliegue**

Una vez generada la imagen, desplegar es tan simple como:

```
docker build -t nombre-app .
docker run -p 8080:8080 nombre-app

```

### **2.4 Ideal para CI/CD**

Docker es estándar en pipelines modernos (GitHub Actions, GitLab CI, Azure DevOps).

---

## **3. Habilitación de Docker en el Proyecto**

Durante la creación del proyecto en Visual Studio / .NET CLI, se seleccionó la casilla:

> "Enable Docker Support"
> 

Esto agregó de forma automática:

- Un archivo **Dockerfile** adaptado para .NET.
- Configuración interna en el IDE para ejecutar la app en contenedores.
- Integración con herramientas como Docker Desktop.

---

## **4. Descripción del Dockerfile en un Proyecto .NET**

El Dockerfile generado por Visual Studio utiliza normalmente **multi-stage builds**, lo cual optimiza el tamaño de la imagen final.

### **Ejemplo del Dockerfile (caso real para .NET 8)**

```
# Etapa 1: Build de la aplicación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar los archivos del proyecto
COPY *.csproj ./
RUN dotnet restore

# Copiar el resto del código
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# Etapa 2: Imagen final optimizada
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copiar el resultado publicado
COPY --from=build /app/publish .

# Puerto donde corre la app
EXPOSE 8080

# Comando de arranque
ENTRYPOINT ["dotnet", "TuProyecto.dll"]

```

### **4.1 Puntos importantes del Dockerfile**

- Usa la imagen oficial de **.NET SDK** para compilar.
- Luego pasa a la imagen oficial **ASP.NET Runtime**, más ligera.
- Expone el puerto **8080**, común en apps .NET.
- Ejecuta tu app con:

```
dotnet TuProyecto.dll

```

---

## **5. Ejecución del Proyecto con Docker**

### **5.1 Construir la imagen**

```
docker build -t proyecto-net .

```

### **5.2 Ejecutar la imagen**

```
docker run -d -p 8080:8080 proyecto-net

```

### **5.3 Ver logs**

```
docker logs -f <container-id>

```

### **5.4 Ver contenedores activos**

```
docker ps

```

---

## **6. Conclusiones**

Integrar Docker desde la creación del proyecto .NET aporta:

- Portabilidad total del entorno.
- Menos errores por diferencias en configuraciones locales.
- Imágenes pequeñas gracias a multi-stage builds.
- Facilidad para pipelines CI/CD.
- Base sólida para despliegues escalables (Kubernetes, Azure Container Apps, etc.).