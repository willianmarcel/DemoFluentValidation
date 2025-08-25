using MediatR;

namespace DemoFluent.Application.Features.Accounts.Commands;

public record WithdrawCommand(Guid AccountId, decimal Amount) : IRequest<Unit>;
