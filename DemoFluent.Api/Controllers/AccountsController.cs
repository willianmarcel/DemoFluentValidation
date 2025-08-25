using DemoFluent.Application.Features.Accounts.Commands;
using DemoFluent.Application.Features.Accounts.Queries;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DemoFluent.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;
    public record WithdrawRequest(decimal Amount);
    public record DepositRequest(decimal Amount);

    public AccountsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    // O IValidator é injetado diretamente no método da action para ser mais específico.
    // Ou poderia ser injetado no construtor da classe.
    public async Task<IActionResult> Create(
        [FromBody] CreateAccountCommand command,
        [FromServices] IValidator<CreateAccountCommand> validator)
    {
        // 1. Executa a validação manualmente
        var validationResult = await validator.ValidateAsync(command);

        // 2. Verifica se a validação falhou
        if (!validationResult.IsValid)
        {
            // Retorna um 400 Bad Request com a lista de erros.
            // Opcional: Você pode criar um método de extensão para transformar
            // os erros de validação em um ProblemDetails para um formato de erro padrão.
            return BadRequest(validationResult.Errors);
        }

        // 3. Se a validação passou, envia o comando para o handler
        var accountId = await _mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { id = accountId }, new { id = accountId });
    }

    [HttpPost("{id}/deposit")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Deposit(
        Guid id,
        [FromBody] DepositRequest request,
        [FromServices] IValidator<DepositCommand> validator)
    {
        var command = new DepositCommand(id, request.Amount);

        var validationResult = await validator.ValidateAsync(command);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPost("{id:guid}/withdraw")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Withdraw(
        Guid id,
        [FromBody] WithdrawRequest request,
        [FromServices] IValidator<WithdrawCommand> validator)
    {
        var command = new WithdrawCommand(id, request.Amount);

        var validationResult = await validator.ValidateAsync(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToDictionary());
        }

        await _mediator.Send(command);
        return NoContent();
    }

    [HttpGet("{id:guid}", Name = "GetById")]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetAccountByIdQuery(id);
        var account = await _mediator.Send(query);

        if (account is null)
        {
            return NotFound();
        }

        return Ok(account);
    }
}
