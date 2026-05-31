using FluentAssertions;
using Xunit;

namespace Donors.Cards.Tests;

public class HealthEndpointTests : IClassFixture<CardsTestFixture>
{
    private readonly CardsTestFixture _fx;
    public HealthEndpointTests(CardsTestFixture fx) => _fx = fx;

    [Fact]
    public async Task GET_health_ok()
    {
        var resp = await _fx.CreateClient().GetAsync("/health");
        resp.IsSuccessStatusCode.Should().BeTrue();
    }
}
