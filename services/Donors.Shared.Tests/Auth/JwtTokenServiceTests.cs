using System.IdentityModel.Tokens.Jwt;
using Donors.Shared.Auth;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Donors.Shared.Tests.Auth;

public class JwtTokenServiceTests
{
    private static JwtTokenService BuildService() =>
        new(Options.Create(new JwtOptions
        {
            SigningKey = "super-secret-key-at-least-32-bytes-long-xx",
            Issuer = "donors-auth",
            Audience = "donors",
            LifetimeDays = 7,
        }));

    [Fact]
    public void Issue_returns_signed_token_with_subject_and_expiry()
    {
        var svc = BuildService();
        var now = new DateTime(2026, 5, 28, 12, 0, 0, DateTimeKind.Utc);

        var result = svc.Issue(subject: "admin", now: now);

        result.Token.Should().NotBeNullOrEmpty();
        result.ExpiresAt.Should().Be(now.AddDays(7));

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.Token);
        jwt.Issuer.Should().Be("donors-auth");
        jwt.Audiences.Should().Contain("donors");
        jwt.Subject.Should().Be("admin");
    }
}
