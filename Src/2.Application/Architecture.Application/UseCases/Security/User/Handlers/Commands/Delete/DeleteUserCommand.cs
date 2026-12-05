namespace Architecture.Application.UseCases.Security.User.Handlers.Commands.Delete;

public class DeleteUserCommand : Command<Guid>
{
    public Guid EntityId { get; set; }

    public DeleteUserCommand(Guid entityId)
    {
        EntityId = entityId;
    }
}
