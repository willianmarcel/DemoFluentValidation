using MediatR;

namespace DemoFluent.Application.Features.Accounts.Queries;

/// <summary>
/// Data Transfer Object (DTO) para expor os dados da conta de forma segura.
/// Evita expor a entidade de domínio diretamente na API.
/// </summary>
public record AccountDto(
    Guid Id,
    string AccountHolderName,
    string Document,
    decimal Balance,
    DateTime CreatedAt
);

/// <summary>
/// Representa a consulta para obter uma conta por seu ID.
/// Implementa IRequest do MediatR, especificando que o tipo de retorno
/// esperado é um AccountDto que pode ser nulo (AccountDto?).
/// </summary>
/// <param name="Id">O identificador único da conta a ser buscada.</param>
public record GetAccountByIdQuery(Guid Id) : IRequest<AccountDto?>;
