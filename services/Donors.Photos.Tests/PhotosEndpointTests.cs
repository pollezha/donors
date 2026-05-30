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

    [Fact]
    public async Task POST_photo_uploads_and_returns_dto()
    {
        _fx.Repo.Store.Clear();
        _fx.Repo.Bytes.Clear();
        var c = _fx.CreateAuthorizedClient();

        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(new byte[] { 0xFF, 0xD8, 0xFF });
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
        content.Add(fileContent, "file", "x.jpg");
        content.Add(new StringContent("d1"), "donorId");
        content.Add(new StringContent("Main"), "category");
        content.Add(new StringContent("0"), "orderIndex");

        var resp = await c.PostAsync("/api/photos", content);

        resp.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await resp.Content.ReadFromJsonAsync<PhotoListItem>();
        dto!.DonorId.Should().Be("d1");
        dto.Category.Should().Be("Main");
        _fx.Repo.Bytes.Values.Single().Should().Equal(new byte[] { 0xFF, 0xD8, 0xFF });
    }

    [Fact]
    public async Task GET_photo_content_returns_bytes()
    {
        _fx.Repo.Store.Clear();
        _fx.Repo.Store["p1"] = new Photo
        {
            Id = "p1", DonorId = "d1", Category = PhotoCategory.Main,
            OrderIndex = 0, Url = "x", ContentType = "image/jpeg",
        };
        _fx.Repo.Bytes["p1"] = new byte[] { 1, 2, 3 };

        var c = _fx.CreateAuthorizedClient();
        var resp = await c.GetAsync("/api/photos/p1/content");

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        resp.Content.Headers.ContentType!.MediaType.Should().Be("image/jpeg");
        (await resp.Content.ReadAsByteArrayAsync()).Should().Equal(new byte[] { 1, 2, 3 });
    }

    [Fact]
    public async Task GET_photo_content_returns_404_when_missing()
    {
        var c = _fx.CreateAuthorizedClient();
        var resp = await c.GetAsync("/api/photos/missing/content");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_photo_removes_returns_204()
    {
        _fx.Repo.Store["p1"] = new Photo { Id = "p1", DonorId = "d1", Category = PhotoCategory.Main };
        _fx.Repo.Bytes["p1"] = new byte[] { 1 };
        var c = _fx.CreateAuthorizedClient();
        var resp = await c.DeleteAsync("/api/photos/p1");
        resp.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _fx.Repo.Store.ContainsKey("p1").Should().BeFalse();
    }

    [Fact]
    public async Task DELETE_photo_returns_404_when_missing()
    {
        var c = _fx.CreateAuthorizedClient();
        var resp = await c.DeleteAsync("/api/photos/missing");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private sealed record PhotoListItem(string Id, string DonorId, string Category, int OrderIndex, string? Url);
}
