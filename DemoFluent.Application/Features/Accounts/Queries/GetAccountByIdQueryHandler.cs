using DemoFluent.Domain.Interfaces;
using MediatR;

namespace DemoFluent.Application.Features.Accounts.Queries;

/// <summary>
/// Handler responsável por processar a GetAccountByIdQuery.
/// </summary>
public class GetAccountByIdQueryHandler : IRequestHandler<GetAccountByIdQuery, AccountDto?>
{
    private readonly IAccountRepository _accountRepository;

    public GetAccountByIdQueryHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    /// <summary>
    /// Método que executa a lógica da query.
    /// </summary>
    /// <param name="request">O objeto da query contendo o ID.</param>
    /// <param name="cancellationToken">O token de cancelamento.</param>
    /// <returns>Retorna o AccountDto se a conta for encontrada, ou null caso contrário.</returns>
    public async Task<AccountDto?> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
    {
        // Utiliza a abstração do repositório para buscar a entidade no banco de dados.
        var account = await _accountRepository.FindByIdAsync(request.Id, cancellationToken);

        // Se a conta não for encontrada, retorna nulo.
        // O controller na camada de API será responsável por traduzir isso em um HTTP 404 Not Found.
        if (account is null)
        {
            return null;
        }

        // Mapeia a entidade de domínio (Account) para o DTO de resposta (AccountDto).
        // Em projetos reais, bibliotecas como o AutoMapper são frequentemente usadas aqui
        // para automatizar esse mapeamento "de-para".
        return new AccountDto(
            account.Id,
            account.AccountHolderName,
            account.Document,
            account.Balance,
            account.CreatedAt
        );
    }
}