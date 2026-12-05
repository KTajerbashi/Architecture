namespace Architecture.WebApi.Controllers.Security;

[Privilege("Security", "Privilege", "دسترسی ها")]
public class PrivilegeController : AuthController
{
    public PrivilegeController(IMediator mediator) : base(mediator)
    {
    }
}
