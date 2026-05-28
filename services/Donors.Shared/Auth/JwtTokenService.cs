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
            notBefore: now,
            expires: expires,
            signingCredentials: creds);
        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return new IssuedToken(jwt, expires);
    }

    public ClaimsPrincipal? Validate(string token) => throw new NotImplementedException();
}
