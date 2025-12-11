using FluentValidation;
using IntegraOne.Application.DTOs;
using IntegraOne.Application.Validators;

namespace IntegraOne.Application.Validators;

public class CompanyCreateValidator : AbstractValidator<CompanyCreateDto>
{
    public CompanyCreateValidator()
    {
        RuleFor(x => x.LegalName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Nit)
            .MaximumLength(20)
            .Must(nit => string.IsNullOrWhiteSpace(nit) || NitGuatemalaValidator.IsValid(nit))
            .WithMessage("NIT inválido para Guatemala (permitido CF o dígitos con opcional guión)");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20);

        RuleFor(x => x.Website)
            .MaximumLength(200);
    }
}
