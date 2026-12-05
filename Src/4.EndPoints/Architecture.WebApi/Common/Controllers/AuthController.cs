
namespace Architecture.WebApi.Common.Controllers;

//[Authorize]
public abstract class AuthController(IMediator mediator) : BaseController(mediator)
{
}
