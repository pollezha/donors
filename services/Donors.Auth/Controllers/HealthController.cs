using Microsoft.AspNetCore.Mvc;

namespace Donors.Auth.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok("ok");
}
