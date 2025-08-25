using MediatR;

namespace DemoFluent.Application.Features.Accounts.Commands
{
    public record DepositCommand(Guid AccountId, decimal Amount) : IRequest<Unit>;
}
