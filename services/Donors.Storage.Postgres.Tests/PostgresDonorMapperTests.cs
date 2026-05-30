using Donors.Shared.Storage.Models;
using Donors.Storage.Postgres;
using FluentAssertions;
using Xunit;

namespace Donors.Storage.Postgres.Tests;

public class PostgresDonorMapperTests
{
    [Fact]
    public void ToDomain_maps_all_fields()
    {
        var row = new DonorRow
        {
            Id = "abc", ExternalId = 140, Name = "NIKITA", DonorType = DonorType.Sperm,
            Age = 24, Eyes = "Green", Tags = new() { "athletic", "tall" },
            PhotoIds = new() { "p1", "p2" },
            CreatedAt = new DateTime(2026, 5, 28, 0, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 5, 29, 0, 0, 0, DateTimeKind.Utc),
        };

        var d = PostgresDonorMapper.ToDomain(row);

        d.Id.Should().Be("abc");
        d.ExternalId.Should().Be(140);
        d.Name.Should().Be("NIKITA");
        d.DonorType.Should().Be(DonorType.Sperm);
        d.Age.Should().Be(24);
        d.Eyes.Should().Be("Green");
        d.Tags.Should().Equal("athletic", "tall");
        d.PhotoIds.Should().Equal("p1", "p2");
        d.CreatedAt.Should().Be(new DateTime(2026, 5, 28, 0, 0, 0, DateTimeKind.Utc));
        d.UpdatedAt.Should().Be(new DateTime(2026, 5, 29, 0, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void ToRow_maps_all_fields_and_copies_lists()
    {
        var d = new Donor
        {
            Id = "abc", Name = "X", DonorType = DonorType.Egg,
            Tags = new[] { "a", "b" }, PhotoIds = new[] { "p1" }, Age = 30,
        };

        var row = PostgresDonorMapper.ToRow(d);

        row.Id.Should().Be("abc");
        row.Name.Should().Be("X");
        row.DonorType.Should().Be(DonorType.Egg);
        row.Age.Should().Be(30);
        row.Tags.Should().Equal("a", "b");
        row.PhotoIds.Should().Equal("p1");
    }
}
