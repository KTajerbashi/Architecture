namespace Architecture.WebApi.Controllers.Security;

public class UserController : AuthController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await Task.CompletedTask;
        return Ok();
    }


}
