using System.Threading;
using System.Threading.Tasks;
using IntegraOne.Domain;
using IntegraOne.Infrastructure;
using IntegraOne.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IntegraOne.Tests;

public class CompanyServiceTests
{
    private static AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "CompanyServiceTests")
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAndGetCompany_Works()
    {
        using var db = CreateInMemoryDb();
        var svc = new CompanyService(db);
        var ct = CancellationToken.None;

        var toCreate = new Company { LegalName = "Empresa S.A.", TradeName = "Empresa", Nit = "12345", VatAffiliated = true };
        var created = await svc.CreateAsync(toCreate, ct);

        Assert.True(created.Id > 0);

        var fetched = await svc.GetAsync(created.Id, ct);
        Assert.NotNull(fetched);
        Assert.Equal("Empresa S.A.", fetched!.LegalName);
    }
}
