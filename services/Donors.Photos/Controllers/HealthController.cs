using Microsoft.AspNetCore.Mvc;
namespace Donors.Photos.Controllers;
[ApiController, Route("health")]
public sealed class HealthController : ControllerBase { [HttpGet] public IActionResult Get() => Ok("ok"); }
