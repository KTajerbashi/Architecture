using Architecture.Application.UseCases.Security.User.Models.DTOs;

namespace Architecture.Application.UseCases.Security.User.Handlers.Queries.ReadUserByGuid;

public class ReadUserByGuidQuery : Query<UserDTO>
{
    public ReadUserByGuidQuery(Guid guid)
    {
        Guid = guid;
    }

    public Guid Guid { get; }
}
