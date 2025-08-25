using DemoFluent.Domain.Entities;
using DemoFluent.Domain.Interfaces;
using MediatR;

namespace DemoFluent.Application.Features.Accounts.Commands;

/// <summary>
/// Handler responsável por processar o comando de criação de conta.
/// </summary>
public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, Guid>
{
    private readonly IAccountRepository _accountRepository;

    public CreateAccountCommandHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    /// <summary>
    /// Executa a lógica de criação da conta.
    /// </summary>
    /// <param name="request">O comando com os dados da nova conta.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>O ID da conta recém-criada.</returns>
    public async Task<Guid> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        // 1. Cria a entidade de domínio a partir dos dados do comando.
        // A lógica de negócio, como a criação do ID e a data, está na própria entidade.
        var account = new Account(
            request.AccountHolderName,
            request.Document,
            request.InitialDeposit
        );

        // 2. Adiciona a nova entidade ao repositório.
        await _accountRepository.AddAsync(account, cancellationToken);

        // 3. Salva as mudanças no banco de dados.
        await _accountRepository.SaveChangesAsync(cancellationToken);

        // 4. Retorna o ID da nova conta.
        return account.Id;
    }
}
