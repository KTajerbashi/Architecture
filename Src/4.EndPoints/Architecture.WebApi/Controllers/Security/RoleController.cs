namespace Architecture.WebApi.Controllers.Security;

[Privilege("Security", "Role", "نقش ها")]
public class RoleController : AuthController
{
    public RoleController(IMediator mediator) : base(mediator)
    {
    }
}
