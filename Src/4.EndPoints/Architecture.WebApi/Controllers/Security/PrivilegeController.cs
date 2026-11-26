namespace Architecture.WebApi.Controllers.Security;

public class PrivilegeController : AuthController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await Task.CompletedTask;
        return Ok();
    }


}
