using Donors.Shared.Auth;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Donors.Shared.Tests.Auth;

public class JwtOptionsTests
{
    [Fact]
    public void Binds_from_configuration()
    {
        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:SigningKey"] = "super-secret-key-at-least-32-bytes-long-xx",
                ["Jwt:Issuer"] = "donors-auth",
                ["Jwt:Audience"] = "donors",
                ["Jwt:LifetimeDays"] = "7",
            })
            .Build();

        var opt = cfg.GetSection("Jwt").Get<JwtOptions>()!;

        opt.SigningKey.Should().HaveLength(42);
        opt.Issuer.Should().Be("donors-auth");
        opt.Audience.Should().Be("donors");
        opt.LifetimeDays.Should().Be(7);
    }
}
