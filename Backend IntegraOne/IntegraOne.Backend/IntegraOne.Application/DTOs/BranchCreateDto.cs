namespace IntegraOne.Application.DTOs;

public class BranchCreateDto
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Nit { get; set; } = string.Empty;
    public string? Address { get; set; }
}
