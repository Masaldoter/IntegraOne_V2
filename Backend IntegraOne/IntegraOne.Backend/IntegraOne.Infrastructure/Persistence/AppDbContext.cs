using IntegraOne.Domain;
using Microsoft.EntityFrameworkCore;

namespace IntegraOne.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Branch> Branches => Set<Branch>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Mapeo mínimo para coincidir con las migraciones existentes
        modelBuilder.Entity<Company>(b =>
        {
            b.ToTable("company");
            b.HasKey(x => x.Id);
            b.Property(x => x.LegalName).IsRequired();
            b.Property(x => x.TradeName);
            b.Property(x => x.FiscalName);
            b.Property(x => x.Nit);
            b.Property(x => x.NitPerBranchEnabled);
            b.Property(x => x.IsIndividualPerson);
            b.Property(x => x.Address);
            b.Property(x => x.PhoneNumber);
            b.Property(x => x.Website);
            b.Property(x => x.VatAffiliated);
            b.Property(x => x.ExternalId);
            b.Property(x => x.CreatedAt);
            b.Property(x => x.UpdatedAt);
            b.Property(x => x.IsDirty);
            b.Property(x => x.LastSyncAt);

            b.HasMany(x => x.Branches)
             .WithOne()
             .HasForeignKey(x => x.CompanyId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Branch>(b =>
        {
            b.ToTable("branch");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired();
            b.Property(x => x.Nit);
            b.Property(x => x.Address);
            b.Property(x => x.ExternalId);
            b.Property(x => x.CreatedAt);
            b.Property(x => x.UpdatedAt);
            b.Property(x => x.IsDirty);
            b.Property(x => x.LastSyncAt);
        });
    }
}
