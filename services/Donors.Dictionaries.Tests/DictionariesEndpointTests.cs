using System.Net;
using System.Text.Json;
using FluentAssertions;

namespace Donors.Dictionaries.Tests;

public class DictionariesEndpointTests : IClassFixture<DictionariesTestFixture>
{
    private readonly DictionariesTestFixture _fx;
    public DictionariesEndpointTests(DictionariesTestFixture fx) => _fx = fx;

    [Fact]
    public async Task GET_health_returns_ok()
    {
        var resp = await _fx.CreateClient().GetAsync("/health");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await resp.Content.ReadAsStringAsync();
        body.Should().ContainAny("ok", "\"ok\"");
    }

    [Fact]
    public async Task GET_api_dictionaries_unauthorized_returns_401()
    {
        var resp = await _fx.CreateClient().GetAsync("/api/dictionaries");
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GET_api_dictionaries_authorized_returns_all_keys()
    {
        var client = _fx.CreateAuthorizedClient();
        var resp = await client.GetAsync("/api/dictionaries");

        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await resp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        root.TryGetProperty("eyes", out _).Should().BeTrue("eyes key should exist");
        root.TryGetProperty("hair", out _).Should().BeTrue("hair key should exist");
        root.TryGetProperty("blood", out _).Should().BeTrue("blood key should exist");
        root.TryGetProperty("country", out _).Should().BeTrue("country key should exist");
    }

    [Fact]
    public async Task GET_api_dictionaries_country_entries_have_code()
    {
        var client = _fx.CreateAuthorizedClient();
        var resp = await client.GetAsync("/api/dictionaries");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await resp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var countries = doc.RootElement.GetProperty("country").EnumerateArray().ToList();
        countries.Should().NotBeEmpty();

        var russia = countries.FirstOrDefault(c =>
            c.TryGetProperty("value", out var v) && v.GetString() == "Russia");
        russia.ValueKind.Should().NotBe(JsonValueKind.Undefined, "Russia should be in country list");
        russia.GetProperty("code").GetString().Should().Be("RU");
    }

    [Fact]
    public async Task GET_api_dictionaries_eyes_returns_eyes_list()
    {
        var client = _fx.CreateAuthorizedClient();
        var resp = await client.GetAsync("/api/dictionaries/eyes");

        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await resp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var entries = doc.RootElement.EnumerateArray().ToList();
        entries.Should().NotBeEmpty();
        entries.All(e => e.TryGetProperty("value", out _)).Should().BeTrue();
    }
}
