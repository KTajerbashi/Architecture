
using Architecture.SharedKernel.MediatR;
using JsonResult = Architecture.SharedKernel.Models.JsonResult;

namespace Architecture.WebApi.Common.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController(IMediator mediator) : ControllerBase
{
    protected readonly IMediator Mediator = mediator;

    // -----------------------------------------
    // Commands
    // -----------------------------------------

    protected virtual async Task<IActionResult> CommandAsync<TCommand>(
        TCommand command,
        CancellationToken cancellationToken = default)
        where TCommand : Command
    {
        await Mediator.Send(command, cancellationToken);

        return Ok(JsonResult.Success<object?>(
            null,
            "Operation completed successfully."));
    }

    protected virtual async Task<IActionResult> CommandAsync<TCommand, TResponse>(
        TCommand command,
        CancellationToken cancellationToken = default)
        where TCommand : Command<TResponse>
    {
        var result = await Mediator.Send(command, cancellationToken);

        return Ok(JsonResult.Success(result));
    }

    // -----------------------------------------
    // Queries
    // -----------------------------------------

    protected virtual async Task<IActionResult> QueryAsync<TQuery, TResponse>(
        TQuery query,
        CancellationToken cancellationToken = default)
        where TQuery : Query<TResponse>
    {
        var result = await Mediator.Send(query, cancellationToken);

        return Ok(JsonResult.Success(result));
    }

    protected virtual async Task<IActionResult> QueryListAsync<TQuery, TResponse>(
        TQuery query,
        CancellationToken cancellationToken = default)
        where TQuery : QueryList<TResponse>
    {
        var result = await Mediator.Send(query, cancellationToken);

        return Ok(JsonResult.Success(result));
    }
}
