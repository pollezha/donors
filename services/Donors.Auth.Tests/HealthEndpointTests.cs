using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Donors.Auth.Tests;

public class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    public HealthEndpointTests(WebApplicationFactory<Program> factory) =>
        _client = factory.CreateClient();

    [Fact]
    public async Task GET_health_returns_200_ok()
    {
        var resp = await _client.GetAsync("/health");
        resp.IsSuccessStatusCode.Should().BeTrue();
        (await resp.Content.ReadAsStringAsync()).Should().Be("\"ok\"");
    }
}
