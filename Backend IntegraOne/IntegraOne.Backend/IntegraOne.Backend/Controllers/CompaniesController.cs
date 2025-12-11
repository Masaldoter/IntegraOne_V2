using IntegraOne.Application;
using IntegraOne.Application.DTOs;
using IntegraOne.Domain;
using Microsoft.AspNetCore.Mvc;

namespace IntegraOne.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _service;
    public CompaniesController(ICompanyService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<CompanyDto>> Create([FromBody] CompanyCreateDto dto, CancellationToken ct)
    {
        var company = new Company
        {
            LegalName = dto.LegalName,
            TradeName = dto.TradeName,
            FiscalName = dto.FiscalName,
            Nit = dto.Nit,
            NitPerBranchEnabled = dto.NitPerBranchEnabled,
            IsIndividualPerson = dto.IsIndividualPerson,
            Address = dto.Address,
            PhoneNumber = dto.PhoneNumber,
            Website = dto.Website,
            VatAffiliated = dto.VatAffiliated
        };

        var created = await _service.CreateAsync(company, ct);
        var result = new CompanyDto(
            created.Id,
            created.LegalName,
            created.TradeName,
            created.FiscalName,
            created.Nit,
            created.NitPerBranchEnabled,
            created.IsIndividualPerson,
            created.Address,
            created.PhoneNumber,
            created.Website,
            created.VatAffiliated);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CompanyDto>> GetById(int id, CancellationToken ct)
    {
        var company = await _service.GetAsync(id, ct);
        if (company == null) return NotFound();
        var result = new CompanyDto(
            company.Id,
            company.LegalName,
            company.TradeName,
            company.FiscalName,
            company.Nit,
            company.NitPerBranchEnabled,
            company.IsIndividualPerson,
            company.Address,
            company.PhoneNumber,
            company.Website,
            company.VatAffiliated);
        return result;
    }
}
