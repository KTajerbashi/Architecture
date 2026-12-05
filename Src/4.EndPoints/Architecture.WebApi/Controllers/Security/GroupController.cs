namespace Architecture.WebApi.Controllers.Security;

[Privilege("Security", "Group", "گروه ها")]
public class GroupController : AuthController
{
    public GroupController(IMediator mediator) : base(mediator)
    {
    }
}
