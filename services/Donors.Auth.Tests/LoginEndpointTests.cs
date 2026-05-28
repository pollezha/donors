using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Donors.Auth.Tests;

public class LoginEndpointTests : IClassFixture<LoginEndpointTests.Fixture>
{
    public sealed class Fixture : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, cfg) =>
            {
                cfg.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:SigningKey"] = "test-signing-key-at-least-32-bytes-long!!",
                    ["Jwt:Issuer"] = "donors-auth",
                    ["Jwt:Audience"] = "donors",
                    ["Jwt:LifetimeDays"] = "7",
                    ["Admin:Login"] = "admin",
                    ["Admin:PasswordHash"] =
                        "$2a$12$CaOPa7nRLu8RpRGE2R/CYuWTIJN1D2wpQBAZrrg6WpEzTfXn2WH5a",
                });
            });
            return base.CreateHost(builder);
        }
    }

    private readonly HttpClient _client;
    public LoginEndpointTests(Fixture f) => _client = f.CreateClient();

    [Fact]
    public async Task POST_login_returns_token_for_valid_credentials()
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/login",
            new { login = "admin", password = "correcthorsebatterystaple" });

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await resp.Content.ReadFromJsonAsync<LoginResponseDto>();
        body!.Token.Should().NotBeNullOrEmpty();
        body.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }

    private sealed record LoginResponseDto(string Token, DateTime ExpiresAt);

    [Theory]
    [InlineData("admin", "wrong-password")]
    [InlineData("not-admin", "correcthorsebatterystaple")]
    [InlineData("", "")]
    public async Task POST_login_returns_401_for_bad_credentials(string login, string password)
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/login", new { login, password });

        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var body = await resp.Content.ReadFromJsonAsync<ErrorBody>();
        body!.Code.Should().Be("invalid_credentials");
    }

    private sealed record ErrorBody(string Code, string Message);
}
