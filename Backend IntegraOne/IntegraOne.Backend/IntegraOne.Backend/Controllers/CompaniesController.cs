using IntegraOne.Application;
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
    public async Task<ActionResult<Company>> Create([FromBody] Company company, CancellationToken ct)
    {
        var created = await _service.CreateAsync(company, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Company>> GetById(int id, CancellationToken ct)
    {
        var company = await _service.GetAsync(id, ct);
        if (company == null) return NotFound();
        return company;
    }
}
