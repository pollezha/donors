using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Donors.Auth.Tests;

public class MeEndpointTests : IClassFixture<LoginEndpointTests.Fixture>
{
    private readonly HttpClient _client;
    public MeEndpointTests(LoginEndpointTests.Fixture f) => _client = f.CreateClient();

    [Fact]
    public async Task GET_me_without_token_returns_401()
    {
        var resp = await _client.GetAsync("/api/auth/me");
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GET_me_with_valid_token_returns_subject()
    {
        var login = await _client.PostAsJsonAsync("/api/auth/login",
            new { login = "admin", password = "correcthorsebatterystaple" });
        var body = await login.Content.ReadFromJsonAsync<LoginResp>();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body!.Token);

        var resp = await _client.GetAsync("/api/auth/me");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await resp.Content.ReadAsStringAsync()).Should().Contain("admin");
    }

    private sealed record LoginResp(string Token, DateTime ExpiresAt);
}
