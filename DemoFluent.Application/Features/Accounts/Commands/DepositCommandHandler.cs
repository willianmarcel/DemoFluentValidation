using DemoFluent.Domain.Interfaces;
using MediatR;

namespace DemoFluent.Application.Features.Accounts.Commands;

/// <summary>
/// Handler responsável por processar o comando de depósito em uma conta.
/// </summary>
public class DepositCommandHandler : IRequestHandler<DepositCommand, Unit>
{
    private readonly IAccountRepository _accountRepository;

    public DepositCommandHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    /// <summary>
    /// Executa a lógica de depósito.
    /// </summary>
    /// <param name="request">O comando com o ID da conta e o valor do depósito.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>Um Unit.Value, indicando que a operação foi concluída.</returns>
    public async Task<Unit> Handle(DepositCommand request, CancellationToken cancellationToken)
    {
        // 1. Busca a conta existente no banco de dados.
        var account = await _accountRepository.FindByIdAsync(request.AccountId, cancellationToken);

        // A validação de existência já foi feita pelo FluentValidation,
        // mas é uma boa prática defensiva verificar se o objeto não é nulo.
        if (account is not null)
        {
            // 2. Chama o método de negócio na entidade de domínio.
            // Isso garante que qualquer regra de negócio (ex: não depositar valor negativo)
            // seja aplicada.
            account.Deposit(request.Amount);

            // 3. Salva o estado atualizado da conta no banco de dados.
            await _accountRepository.SaveChangesAsync(cancellationToken);
        }

        // 4. Retorna Unit.Value para indicar que a operação (comando) foi concluída.
        // Comandos que não retornam dados específicos geralmente retornam 'Unit'.
        return Unit.Value;
    }
}
