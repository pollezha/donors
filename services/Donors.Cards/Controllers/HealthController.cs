using Microsoft.AspNetCore.Mvc;

namespace Donors.Cards.Controllers;

[ApiController, Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet] public IActionResult Get() => Ok("ok");
}
