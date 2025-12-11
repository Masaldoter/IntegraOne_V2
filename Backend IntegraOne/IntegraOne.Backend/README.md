# IntegraOne Backend

## Requisitos
- .NET SDK 10
- Docker Desktop
- SQL Server (opcional si usas instancia local)

## Desarrollo (Local)
1. Ajusta `appsettings.Development.json` (ya configurado a `MASALDOTERGT/IntegraOneV2`).
2. Ejecuta:
```
dotnet restore ./IntegraOne.Backend.sln
dotnet build ./IntegraOne.Backend.sln
```
3. Ejecuta API:
```
dotnet run --project ./IntegraOne.Backend/IntegraOne.API.csproj --launch-profile https
```
4. Swagger:
- http: `http://localhost:5142/swagger`
- https: `https://localhost:7124/swagger`

## Base de datos (Docker)
1. Levanta SQL Server:
```
docker compose -f ./docker-compose.yml pull
docker compose -f ./docker-compose.yml up -d
```
2. Configura `appsettings.Development.json` con:
```
Server=localhost,1433;Database=IntegraOneV2;User Id=IntegraOne_User;Password=260618;TrustServerCertificate=True;
```
3. Migraciones EF Core:
```
dotnet tool install --global dotnet-ef
 dotnet ef migrations add InitialCreate -p ./IntegraOne.Infrastructure/IntegraOne.Infrastructure.csproj -s ./IntegraOne.Backend/IntegraOne.API.csproj
 dotnet ef database update -p ./IntegraOne.Infrastructure/IntegraOne.Infrastructure.csproj -s ./IntegraOne.Backend/IntegraOne.API.csproj
```

## Pruebas
- Unitarias e Integración con xUnit:
```
dotnet test ./IntegraOne.Backend.sln
```
- En entorno de test se usa EF InMemory si `appsettings.Test.json` define `UseInMemoryDatabase: true`.

## Notas de Swagger
- Usamos Swashbuckle (UI y generación). No mezclamos `AddOpenApi` de Microsoft para evitar conflictos.

## Estructura
- API (Controllers, Program)
- Application (DTOs, Interfaces, Validators)
- Domain (Entidades)
- Infrastructure (EF Core, Services)
- Shared, Tests

## Seguridad y próximos pasos
- Añadir JWT + políticas.
- Añadir health checks y Serilog.
- CI/CD: GitHub Actions con build/test y publish imagen Docker.
