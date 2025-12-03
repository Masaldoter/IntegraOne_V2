using IntegraOne.Infrastructure;
using IntegraOne.Infrastructure.Services;
using IntegraOne.Application;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=IntegraOneV2;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(connectionString));

builder.Services.AddScoped<ICompanyService, CompanyService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Nota: la migración de base de datos no se ejecuta automáticamente para evitar fallos
// en entornos sin SQL Server o con cambios pendientes de modelo.

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
