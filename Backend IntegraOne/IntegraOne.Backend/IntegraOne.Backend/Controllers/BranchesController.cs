using IntegraOne.Application.DTOs;
using IntegraOne.Application.Validators;
using IntegraOne.Infrastructure;
using IntegraOne.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntegraOne.Backend.Controllers;

[ApiController]
[Route("api/companies/{companyId:int}/branches")]
public class BranchesController : ControllerBase
{
    private readonly AppDbContext _db;
    public BranchesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BranchDto>>> Get(int companyId)
    {
        var exists = await _db.Companies.AnyAsync(c => c.Id == companyId);
        if (!exists) return NotFound();
        var branches = await _db.Branches.Where(b => b.CompanyId == companyId)
            .Select(b => new BranchDto(b.Id, b.CompanyId, b.Name, b.Nit, b.Address))
            .ToListAsync();
        return Ok(branches);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BranchDto>> GetById(int companyId, int id)
    {
        var branch = await _db.Branches.FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == companyId);
        if (branch == null) return NotFound();
        return Ok(new BranchDto(branch.Id, branch.CompanyId, branch.Name, branch.Nit, branch.Address));
    }

    [HttpPost]
    public async Task<ActionResult<BranchDto>> Create(int companyId, [FromBody] BranchCreateDto dto)
    {
        if (companyId != dto.CompanyId) return BadRequest("CompanyId en ruta y cuerpo no coinciden");
        var validator = new BranchCreateValidator();
        var result = validator.Validate(dto);
        if (!result.IsValid) return ValidationProblem(new ValidationProblemDetails(result.ToDictionary()));

        var company = await _db.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
        if (company == null) return NotFound("Empresa no encontrada");

        if (!company.NitPerBranchEnabled && dto.Nit != company.Nit)
        {
            return BadRequest("NIT por sucursal deshabilitado: debe coincidir con NIT de empresa");
        }

        var now = DateTime.UtcNow;
        var branch = new Branch
        {
            CompanyId = companyId,
            Name = dto.Name,
            Nit = dto.Nit,
            Address = dto.Address,
            CreatedAt = now,
            UpdatedAt = now,
            IsDirty = true
        };
        _db.Branches.Add(branch);
        await _db.SaveChangesAsync();

        var outDto = new BranchDto(branch.Id, branch.CompanyId, branch.Name, branch.Nit, branch.Address);
        return CreatedAtAction(nameof(GetById), new { companyId, id = branch.Id }, outDto);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BranchDto>> Update(int companyId, int id, [FromBody] BranchUpdateDto dto)
    {
        var validator = new BranchUpdateValidator();
        var result = validator.Validate(dto);
        if (!result.IsValid) return ValidationProblem(new ValidationProblemDetails(result.ToDictionary()));

        var branch = await _db.Branches.FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == companyId);
        if (branch == null) return NotFound();

        var company = await _db.Companies.FirstAsync(c => c.Id == companyId);
        if (!company.NitPerBranchEnabled && dto.Nit != company.Nit)
        {
            return BadRequest("NIT por sucursal deshabilitado: debe coincidir con NIT de empresa");
        }

        branch.Name = dto.Name;
        branch.Nit = dto.Nit;
        branch.Address = dto.Address;
        branch.UpdatedAt = DateTime.UtcNow;
        branch.IsDirty = true;
        await _db.SaveChangesAsync();

        return Ok(new BranchDto(branch.Id, branch.CompanyId, branch.Name, branch.Nit, branch.Address));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int companyId, int id)
    {
        var branch = await _db.Branches.FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == companyId);
        if (branch == null) return NotFound();
        _db.Branches.Remove(branch);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
