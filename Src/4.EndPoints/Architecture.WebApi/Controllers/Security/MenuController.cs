namespace Architecture.WebApi.Controllers.Security;

public class MenuController : AuthController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await Task.CompletedTask;
        return Ok();
    }


}
