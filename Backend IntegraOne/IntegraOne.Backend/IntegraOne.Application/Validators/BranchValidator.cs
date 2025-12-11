using FluentValidation;
using IntegraOne.Application.DTOs;

namespace IntegraOne.Application.Validators;

public class BranchCreateValidator : AbstractValidator<BranchCreateDto>
{
    public BranchCreateValidator()
    {
        RuleFor(x => x.CompanyId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Nit).NotEmpty().MaximumLength(20)
            .Must(IsValidGuatemalaNit).WithMessage("NIT inválido para Guatemala (usar dígitos con guion opcional o 'CF')");
        RuleFor(x => x.Address).MaximumLength(400);
    }

    public static bool IsValidGuatemalaNit(string nit)
    {
        if (string.IsNullOrWhiteSpace(nit)) return false;
        var v = nit.Trim().ToUpperInvariant();
        if (v == "CF") return true;
        // formato dígitos con guion opcional antes del dígito verificador
        return System.Text.RegularExpressions.Regex.IsMatch(v, "^\\d{4,9}-?\\d$");
    }
}

public class BranchUpdateValidator : AbstractValidator<BranchUpdateDto>
{
    public BranchUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Nit).NotEmpty().MaximumLength(20)
            .Must(BranchCreateValidator.IsValidGuatemalaNit).WithMessage("NIT inválido para Guatemala");
        RuleFor(x => x.Address).MaximumLength(400);
    }
}
