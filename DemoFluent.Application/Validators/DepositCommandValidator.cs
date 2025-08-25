using DemoFluent.Application.Features.Accounts.Commands;
using DemoFluent.Domain.Interfaces;
using FluentValidation;

namespace DemoFluent.Application.Validators;

public class DepositCommandValidator : AbstractValidator<DepositCommand>
{
    private readonly IAccountRepository _accountRepository;

    public DepositCommandValidator(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;

        RuleFor(d => d.Amount)
            .GreaterThan(0).WithMessage("O valor do depósito deve ser maior que zero.");

        RuleFor(d => d.AccountId)
            .NotEmpty()
            // Validação Assíncrona: consultando o banco para ver se a conta existe
            .MustAsync(async (accountId, cancellationToken) =>
            {
                var accountExists = await _accountRepository.ExistsAsync(accountId);
                return accountExists;
            }).WithMessage("A conta especificada não existe.");
    }
}
