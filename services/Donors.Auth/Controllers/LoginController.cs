using Donors.Auth.Dto;
using Donors.Auth.Options;
using Donors.Shared.Auth;
using Donors.Shared.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Donors.Auth.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class LoginController : ControllerBase
{
    private readonly AdminCredentialsOptions _admin;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;

    public LoginController(
        IOptions<AdminCredentialsOptions> admin,
        IPasswordHasher hasher,
        IJwtTokenService jwt)
    {
        _admin = admin.Value;
        _hasher = hasher;
        _jwt = jwt;
    }

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest req)
    {
        var loginOk = string.Equals(req.Login, _admin.Login, StringComparison.Ordinal);
        var passwordOk = _hasher.Verify(req.Password, _admin.PasswordHash);
        if (!loginOk || !passwordOk)
        {
            return Unauthorized(
                new ErrorResponse("invalid_credentials", "Login or password is wrong"));
        }

        var issued = _jwt.Issue(subject: _admin.Login, now: DateTime.UtcNow);
        return Ok(new LoginResponse(issued.Token, issued.ExpiresAt));
    }
}
