namespace Architecture.WebApi.Controllers.Security;

public class GroupController : AuthController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await Task.CompletedTask;
        return Ok();
    }


}
