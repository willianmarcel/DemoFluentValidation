using MediatR;

namespace DemoFluent.Application.Features.Accounts.Commands
{
    // Usando MediatR para um padrão CQRS simples
    public record CreateAccountCommand(string AccountHolderName, string Document, decimal InitialDeposit) : IRequest<Guid>;

    // O Handler da lógica de negócio viria aqui...
}
