using Microsoft.AspNetCore.Mvc;

namespace Architecture.WebApi.Common.Controllers;

[ApiController]
[Route("[controller]")]
public abstract class BaseController : ControllerBase
{

}
