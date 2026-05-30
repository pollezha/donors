using System.Net;
using System.Net.Http.Json;
using Donors.Shared.Storage.Models;
using FluentAssertions;
using Xunit;

namespace Donors.Photos.Tests;

public class PhotosEndpointTests : IClassFixture<PhotosTestFixture>
{
    private readonly PhotosTestFixture _fx;
    public PhotosEndpointTests(PhotosTestFixture fx) => _fx = fx;

    [Fact]
    public async Task GET_photos_by_donor_returns_list()
    {
        _fx.Repo.Store.Clear();
        _fx.Repo.Store["p1"] = new Photo { Id = "p1", DonorId = "d1", Category = PhotoCategory.Main, OrderIndex = 0, Url = "u1" };
        _fx.Repo.Store["p2"] = new Photo { Id = "p2", DonorId = "d1", Category = PhotoCategory.Gallery, OrderIndex = 1, Url = "u2" };
        _fx.Repo.Store["p3"] = new Photo { Id = "p3", DonorId = "other", Category = PhotoCategory.Main, OrderIndex = 0, Url = "u3" };

        var c = _fx.CreateAuthorizedClient();
        var resp = await c.GetAsync("/api/photos?donorId=d1");

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var arr = await resp.Content.ReadFromJsonAsync<PhotoListItem[]>();
        arr!.Select(p => p.Id).Should().BeEquivalentTo(new[] { "p1", "p2" });
    }

    private sealed record PhotoListItem(string Id, string DonorId, string Category, int OrderIndex, string? Url);
}
