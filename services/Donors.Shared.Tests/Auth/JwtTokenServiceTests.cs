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

    [Fact]
    public void Validate_returns_principal_for_valid_token()
    {
        var svc = BuildService();
        var now = DateTime.UtcNow;
        var issued = svc.Issue("admin", now);

        var principal = svc.Validate(issued.Token);

        principal.Should().NotBeNull();
        principal!.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            .Should().Be("admin")
            .And.Subject.Should().NotBeNull();
    }

    [Fact]
    public void Validate_returns_null_for_tampered_token()
    {
        var svc = BuildService();
        var issued = svc.Issue("admin", DateTime.UtcNow);
        var tampered = issued.Token[..^4] + "AAAA";

        svc.Validate(tampered).Should().BeNull();
    }

    [Fact]
    public void Validate_returns_null_for_expired_token()
    {
        var svc = BuildService();
        var issued = svc.Issue("admin", DateTime.UtcNow.AddDays(-8));

        svc.Validate(issued.Token).Should().BeNull();
    }
}
