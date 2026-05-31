using Donors.Shared.Storage.Models;
using Donors.Storage.Postgres;
using FluentAssertions;
using Xunit;

namespace Donors.Storage.Postgres.Tests;

public class PostgresPhotoMapperTests
{
    [Fact]
    public void ToDomain_maps_fields_and_builds_proxy_url()
    {
        var row = new PhotoRow
        {
            Id = "ph1", DonorId = "d1", Category = PhotoCategory.Gallery, OrderIndex = 2,
            ContentType = "image/jpeg", FileName = "x.jpg", BlobKey = "ph1.jpg",
            CreatedAt = new DateTime(2026, 5, 31, 0, 0, 0, DateTimeKind.Utc),
        };

        var p = PostgresPhotoMapper.ToDomain(row);

        p.Id.Should().Be("ph1");
        p.DonorId.Should().Be("d1");
        p.Category.Should().Be(PhotoCategory.Gallery);
        p.OrderIndex.Should().Be(2);
        p.ContentType.Should().Be("image/jpeg");
        p.Url.Should().Be("/api/photos/ph1/content");   // proxy path, not the blob key
        p.CreatedAt.Should().Be(new DateTime(2026, 5, 31, 0, 0, 0, DateTimeKind.Utc));
    }
}
