using Architecture.Application.UseCases.Security.User.Handlers.Commands.Create;
using Architecture.Application.UseCases.Security.User.Handlers.Commands.Delete;
using Architecture.Application.UseCases.Security.User.Handlers.Commands.Update;
using Architecture.Application.UseCases.Security.User.Handlers.Queries.ReadAllUsers;
using Architecture.Application.UseCases.Security.User.Handlers.Queries.ReadUserByGuid;
using Architecture.Application.UseCases.Security.User.Handlers.Queries.ReadUserById;
using Architecture.Application.UseCases.Security.User.Models.DTOs;

namespace Architecture.WebApi.Controllers.Security;

[Privilege("Security", "User", "کاربران")]
public class UserController(IMediator mediator)
    : BaseController(mediator)
{
    [HttpPost]
    public Task<IActionResult> Create(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        return CommandAsync<CreateUserCommand, Guid>(command, cancellationToken);
    }

    [HttpPut]
    public Task<IActionResult> Update(
        UpdateUserCommand command,
        CancellationToken cancellationToken)
    {
        return CommandAsync<UpdateUserCommand, Guid>(command, cancellationToken);
    }

    [HttpDelete("{entityId:guid}")]
    public Task<IActionResult> Delete(
        Guid entityId,
        CancellationToken cancellationToken)
    {
        return CommandAsync<DeleteUserCommand, Guid>(new(entityId), cancellationToken);
    }

    [HttpGet("{entityId:guid}")]
    public Task<IActionResult> ReadById(
        Guid entityId,
        CancellationToken cancellationToken)
    {
        return QueryAsync<ReadUserByIdQuery, UserDTO>(
            new ReadUserByIdQuery(entityId),
            cancellationToken);
    }

    [HttpGet("guid/{guid:guid}")]
    public Task<IActionResult> ReadByGuid(
        Guid guid,
        CancellationToken cancellationToken)
    {
        return QueryAsync<ReadUserByGuidQuery, UserDTO>(
            new ReadUserByGuidQuery(guid),
            cancellationToken);
    }

    [HttpGet]
    public Task<IActionResult> ReadAll(string query, int take, int skip, CancellationToken cancellationToken)
    {
        return QueryListAsync<ReadAllUsersQuery, UserDTO>(
            new ReadAllUsersQuery(query, take, skip),
            cancellationToken);
    }
}
