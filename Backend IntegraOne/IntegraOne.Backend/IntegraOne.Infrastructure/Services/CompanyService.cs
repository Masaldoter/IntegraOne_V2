using IntegraOne.Application;
using IntegraOne.Domain;
using Microsoft.EntityFrameworkCore;

namespace IntegraOne.Infrastructure.Services;

public class CompanyService : ICompanyService
{
    private readonly AppDbContext _db;
    public CompanyService(AppDbContext db) => _db = db;

    public async Task<Company> CreateAsync(Company company, CancellationToken ct = default)
    {
        _db.Companies.Add(company);
        await _db.SaveChangesAsync(ct);
        return company;
    }

    public Task<Company?> GetAsync(int id, CancellationToken ct = default)
        => _db.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
}
