using DemoFluent.Domain.Interfaces;
using MediatR;

namespace DemoFluent.Application.Features.Accounts.Commands;

public class WithdrawCommandHandler : IRequestHandler<WithdrawCommand, Unit>
{
    private readonly IAccountRepository _accountRepository;

    public WithdrawCommandHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<Unit> Handle(WithdrawCommand request, CancellationToken cancellationToken)
    {
        var account = await _accountRepository.FindByIdAsync(request.AccountId, cancellationToken);

        if (account is not null)
        {
            // A lógica de negócio é delegada para a entidade de domínio
            account.Withdraw(request.Amount);
            await _accountRepository.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }
}
