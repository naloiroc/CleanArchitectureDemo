using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected IActionResult Success()
    {
        return Ok();
    }

    protected IActionResult Failure()
    {
        return BadRequest();
    }
}