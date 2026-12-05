namespace Architecture.WebApi.Controllers.Security;

[Privilege("Security", "Menu", "منو")]
public class MenuController : AuthController
{
    public MenuController(IMediator mediator) : base(mediator)
    {
    }
}
