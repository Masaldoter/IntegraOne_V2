namespace IntegraOne.Application.DTOs;

public record BranchDto(int Id, int CompanyId, string Name, string? Nit, string? Address);
