using Architecture.Application.UseCases.Security.User.Models.DTOs;

namespace Architecture.Application.UseCases.Security.User.Handlers.Queries.ReadUserById;

public class ReadUserByIdQuery : Query<UserDTO>
{
    public Guid EntityId { get; set; }

    public ReadUserByIdQuery(Guid entityId)
    {
        EntityId = entityId;
    }
}

