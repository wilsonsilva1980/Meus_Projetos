using ClienteApi.Models.DTOs;
using FluentValidation;

namespace ClienteApi.Validators;

/// <summary>
/// FluentValidation validator for ClienteUpdateDto
/// </summary>
public class ClienteUpdateValidator : AbstractValidator<ClienteUpdateDto>
{
    public ClienteUpdateValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome is required")
            .MaximumLength(100).WithMessage("Nome cannot exceed 100 characters");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("CPF is required")
            .Must(CpfValidator.IsValid).WithMessage("Invalid CPF. Please provide a valid CPF number");

        RuleFor(x => x.Rg)
            .Must(RgValidator.IsValid).WithMessage("Invalid RG format")
            .When(x => !string.IsNullOrWhiteSpace(x.Rg));

        RuleFor(x => x.CodigoCliente)
            .NotEmpty().WithMessage("CodigoCliente is required")
            .MaximumLength(20).WithMessage("CodigoCliente cannot exceed 20 characters")
            .Matches(@"^[a-zA-Z0-9]+$").WithMessage("CodigoCliente must contain only alphanumeric characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .MaximumLength(150).WithMessage("Email cannot exceed 150 characters")
            .EmailAddress().WithMessage("Invalid email format");
    }
}
