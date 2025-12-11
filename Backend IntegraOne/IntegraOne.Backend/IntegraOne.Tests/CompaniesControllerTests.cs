using System.Net.Http.Json;
using System.Threading.Tasks;
using IntegraOne.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace IntegraOne.Tests;

public class CompaniesControllerTests
{
    private readonly WebApplicationFactory<Program> _factory;
    public CompaniesControllerTests()
    {
        System.Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Test");
        _factory = new WebApplicationFactory<Program>();
    }

    [Fact]
    public async Task PostAndGetCompany_ReturnsDto()
    {
        var client = _factory.CreateClient();

        var create = new CompanyCreateDto(
            LegalName: "Legal Test",
            TradeName: "Trade",
            FiscalName: "Razon Social",
            Nit: "CF",
            NitPerBranchEnabled: false,
            IsIndividualPerson: false,
            Address: "Zona 1",
            PhoneNumber: "5555-5555",
            Website: "https://empresa.test",
            VatAffiliated: true);
        var post = await client.PostAsJsonAsync("/api/companies", create);
        post.EnsureSuccessStatusCode();

        var createdDto = await post.Content.ReadFromJsonAsync<CompanyDto>();
        Assert.NotNull(createdDto);

        var get = await client.GetAsync($"/api/companies/{createdDto!.Id}");
        get.EnsureSuccessStatusCode();

        var fetchedDto = await get.Content.ReadFromJsonAsync<CompanyDto>();
        Assert.NotNull(fetchedDto);
        Assert.Equal("Legal Test", fetchedDto!.LegalName);
    }
}
