using IntegraOne.Domain;
using Microsoft.EntityFrameworkCore;

namespace IntegraOne.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Company> Companies => Set<Company>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Mapeo mínimo para coincidir con las migraciones existentes
        modelBuilder.Entity<Company>(b =>
        {
            b.ToTable("company");
            b.HasKey(x => x.Id);
            b.Property(x => x.LegalName).IsRequired();
        });
    }
}
