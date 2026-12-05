namespace Architecture.Application.UseCases.Security.User.Handlers.Commands.Update;

public class UpdateUserRequest : Command<Guid>
{
}
public class UpdateUserCommand : Command<Guid>
{
    public Guid EntityId { get; set; }
    public UpdateUserRequest Request { get; set; }
    public UpdateUserCommand(Guid entityId, UpdateUserRequest request)
    {
        EntityId = entityId;
        Request = request;
    }

}
