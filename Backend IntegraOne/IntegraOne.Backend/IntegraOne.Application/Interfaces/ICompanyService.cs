using IntegraOne.Domain;

namespace IntegraOne.Application;

public interface ICompanyService
{
    Task<Company> CreateAsync(Company company, CancellationToken ct = default);
    Task<Company?> GetAsync(int id, CancellationToken ct = default);
}
