using Donors.Shared.Storage.Models;
using Donors.Storage.Postgres;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Xunit;

namespace Donors.Storage.Postgres.Tests;

public class PostgresPhotoRepositoryTests
{
    private static readonly InMemoryDatabaseRoot _root = new();
    private readonly string _dbName = Guid.NewGuid().ToString();
    private readonly FakePhotoBlobStore _blob = new();

    private DonorsDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DonorsDbContext>()
            .UseInMemoryDatabase(_dbName, _root)
            .Options;
        return new DonorsDbContext(options);
    }

    private PostgresPhotoRepository NewRepo() => new(CreateContext(), _blob);

    private static MemoryStream Bytes(params byte[] b) => new(b);

    [Fact]
    public async Task UploadAsync_stores_metadata_and_bytes_and_returns_proxy_url()
    {
        using var file = Bytes(0xFF, 0xD8, 0xFF);
        var photo = await NewRepo().UploadAsync("d1", PhotoCategory.Main, 0, file, "x.jpg", "image/jpeg");

        photo.Id.Should().NotBeNullOrEmpty();
        photo.DonorId.Should().Be("d1");
        photo.Category.Should().Be(PhotoCategory.Main);
        photo.OrderIndex.Should().Be(0);
        photo.ContentType.Should().Be("image/jpeg");
        photo.Url.Should().Be($"/api/photos/{photo.Id}/content");
        _blob.Store.Should().ContainSingle();                         // bytes persisted to blob
        _blob.Store.Values.Single().Should().Equal(new byte[] { 0xFF, 0xD8, 0xFF });

        var fetched = await NewRepo().GetByIdAsync(photo.Id);
        fetched.Should().NotBeNull();
        fetched!.DonorId.Should().Be("d1");
    }

    [Fact]
    public async Task GetByDonorAsync_returns_only_that_donor_ordered_by_index()
    {
        var repo = NewRepo();
        await repo.UploadAsync("d1", PhotoCategory.Gallery, 1, Bytes(1), "b.jpg", "image/jpeg");
        await repo.UploadAsync("d1", PhotoCategory.Main, 0, Bytes(2), "a.jpg", "image/jpeg");
        await repo.UploadAsync("other", PhotoCategory.Main, 0, Bytes(3), "c.jpg", "image/jpeg");

        var list = await NewRepo().GetByDonorAsync("d1");
        list.Select(p => p.OrderIndex).Should().Equal(0, 1);          // ordered by OrderIndex
        list.Should().OnlyContain(p => p.DonorId == "d1");
    }

    [Fact]
    public async Task OpenContentAsync_returns_bytes_for_existing_photo()
    {
        var created = await NewRepo().UploadAsync("d1", PhotoCategory.Main, 0, Bytes(1, 2, 3), "x.jpg", "image/jpeg");

        await using var s = await NewRepo().OpenContentAsync(created.Id);
        s.Should().NotBeNull();
        using var ms = new MemoryStream();
        await s!.CopyToAsync(ms);
        ms.ToArray().Should().Equal(new byte[] { 1, 2, 3 });
    }

    [Fact]
    public async Task OpenContentAsync_and_GetByIdAsync_return_null_when_missing()
    {
        (await NewRepo().OpenContentAsync("nope")).Should().BeNull();
        (await NewRepo().GetByIdAsync("nope")).Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_removes_row_and_blob_and_reports_bool()
    {
        var created = await NewRepo().UploadAsync("d1", PhotoCategory.Main, 0, Bytes(7), "x.jpg", "image/jpeg");

        (await NewRepo().DeleteAsync(created.Id)).Should().BeTrue();
        (await NewRepo().GetByIdAsync(created.Id)).Should().BeNull();
        _blob.Store.Should().BeEmpty();                               // blob also deleted
        (await NewRepo().DeleteAsync(created.Id)).Should().BeFalse(); // already gone
    }
}
