using DemoFluent.Application.Features.Accounts.Commands;
using FluentValidation;

namespace DemoFluent.Application.Validators;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(c => c.AccountHolderName)
            .NotEmpty().WithMessage("O nome do titular é obrigatório.")
            .Length(3, 100).WithMessage("O nome do titular deve ter entre 3 e 100 caracteres.");

        RuleFor(c => c.Document)
            .NotEmpty().WithMessage("O documento é obrigatório.")
            .Must(BeAValidDocument).WithMessage("O documento (CPF/CNPJ) é inválido.");

        RuleFor(c => c.InitialDeposit)
            .GreaterThanOrEqualTo(100).WithMessage("O depósito inicial mínimo é de R$ 100,00.");
    }

    // Exemplo de um validador customizado simples
    private bool BeAValidDocument(string document)
    {
        // Aqui entraria uma lógica real de validação de CPF ou CNPJ
        return document.Length == 11 || document.Length == 14;
    }
}
