namespace IntegraOne.Application.DTOs;

public record CompanyCreateDto(
	string LegalName,
	string? TradeName,
	string? FiscalName,
	string? Nit,
	bool NitPerBranchEnabled,
	bool IsIndividualPerson,
	string? Address,
	string? PhoneNumber,
	string? Website,
	bool VatAffiliated);
