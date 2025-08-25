using DemoFluent.Application.Features.Accounts.Commands;
using DemoFluent.Domain.Entities;
using DemoFluent.Domain.Interfaces;
using FluentValidation;

namespace DemoFluent.Application.Validators;

public class WithdrawCommandValidator : AbstractValidator<WithdrawCommand>
{
    private readonly IAccountRepository _accountRepository;

    public WithdrawCommandValidator(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;

        RuleFor(c => c.Amount)
            .GreaterThan(0).WithMessage("O valor do saque deve ser positivo.")
            // **Regra 1: Regra de Negócio Customizada com Must**
            .Must(BeAMultipleOfTen).WithMessage("O valor do saque deve ser um múltiplo de R$ 10,00.");

        // **Regras 2, 3 e 4: Validação Assíncrona e Contextual**
        // Usamos CustomAsync para buscar a conta UMA VEZ e aplicar várias regras.
        // Isso é muito mais eficiente do que fazer múltiplas chamadas com MustAsync.
        RuleFor(c => c) // Validando o objeto de comando como um todo
            .CustomAsync(async (command, context, cancellationToken) =>
            {
                var account = await _accountRepository.FindByIdAsync(command.AccountId, cancellationToken);

                if (account == null)
                {
                    // Adicionamos a falha ao contexto de validação
                    context.AddFailure("Conta", "A conta especificada não existe.");
                    return;
                }

                // **Regra 2: Saldo Insuficiente (Dependente do Banco de Dados)**
                if (command.Amount > account.Balance)
                {
                    context.AddFailure("Amount", $"Saldo insuficiente. Seu saldo atual é de {account.Balance:C}.");
                }

                // **Regra 3: Status da Conta (Validação de Estado)**
                if (account.Status == AccountStatus.Frozen)
                {
                    context.AddFailure("AccountId", "Esta conta está congelada e não permite saques no momento.");
                }

                // **Regra 4: Limite para Contas Novas (Validação Condicional e Temporal)**
                bool isNewAccount = account.CreatedAt > DateTime.UtcNow.AddDays(-30);
                if (isNewAccount && command.Amount > 500)
                {
                    context.AddFailure("Amount", "Contas com menos de 30 dias de criação têm um limite de saque de R$ 500,00.");
                }
            });
    }

    private bool BeAMultipleOfTen(decimal amount)
    {
        return amount % 10 == 0;
    }
}
