using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Donors.Shared.Auth;

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _opt;
    private readonly SymmetricSecurityKey _key;

    public JwtTokenService(IOptions<JwtOptions> opt)
    {
        _opt = opt.Value;
        _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.SigningKey));
    }

    public IssuedToken Issue(string subject, DateTime now)
    {
        var expires = now.AddDays(_opt.LifetimeDays);
        var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _opt.Issuer,
            audience: _opt.Audience,
            claims: new[] { new Claim(JwtRegisteredClaimNames.Sub, subject) },
            notBefore: now.AddSeconds(-5),
            expires: expires,
            signingCredentials: creds);
        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return new IssuedToken(jwt, expires);
    }

    public static TokenValidationParameters BuildValidationParameters(
        JwtOptions opt, SymmetricSecurityKey key) => new()
    {
        ValidateIssuer = true,
        ValidIssuer = opt.Issuer,
        ValidateAudience = true,
        ValidAudience = opt.Audience,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,
        ClockSkew = TimeSpan.Zero,
        NameClaimType = ClaimTypes.NameIdentifier,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
    };

    public ClaimsPrincipal? Validate(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var parameters = BuildValidationParameters(_opt, _key);
        try
        {
            return handler.ValidateToken(token, parameters, out _);
        }
        catch (SecurityTokenException)
        {
            return null;
        }
    }
}
