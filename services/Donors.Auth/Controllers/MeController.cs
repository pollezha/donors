using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Donors.Auth.Controllers;

[ApiController]
[Route("api/auth/me")]
[Authorize]
public sealed class MeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { sub = User.Identity?.Name });
}
