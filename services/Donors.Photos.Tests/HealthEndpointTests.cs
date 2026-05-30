using FluentAssertions;
using Xunit;
namespace Donors.Photos.Tests;
public class HealthEndpointTests : IClassFixture<PhotosTestFixture>
{
    private readonly PhotosTestFixture _fx;
    public HealthEndpointTests(PhotosTestFixture fx) => _fx = fx;
    [Fact] public async Task GET_health_ok()
        => (await _fx.CreateClient().GetAsync("/health")).IsSuccessStatusCode.Should().BeTrue();
}
