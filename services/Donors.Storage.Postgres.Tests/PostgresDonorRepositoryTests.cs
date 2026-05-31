using Donors.Shared.Storage.Filters;
using Donors.Shared.Storage.Models;
using Donors.Storage.Postgres;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Xunit;

namespace Donors.Storage.Postgres.Tests;

public class PostgresDonorRepositoryTests
{
    // A shared in-memory store root + a unique DB name per test instance (xUnit creates a
    // fresh test-class instance per [Fact]) gives data sharing across contexts within a test
    // and full isolation between tests — no real database, no Docker.
    private static readonly InMemoryDatabaseRoot _root = new();
    private readonly string _dbName = Guid.NewGuid().ToString();

    private DonorsDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DonorsDbContext>()
            .UseInMemoryDatabase(_dbName, _root)
            .Options;
        return new DonorsDbContext(options);
    }

    private PostgresDonorRepository NewRepo() => new(CreateContext());

    [Fact]
    public async Task CreateAsync_then_GetByIdAsync_round_trips()
    {
        var created = await NewRepo().CreateAsync(new Donor
        {
            Name = "NIKITA", DonorType = DonorType.Sperm, Age = 24,
            Tags = new[] { "tall" },
        });

        created.Id.Should().NotBeNullOrEmpty();
        created.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);

        var fetched = await NewRepo().GetByIdAsync(created.Id);
        fetched.Should().NotBeNull();
        fetched!.Name.Should().Be("NIKITA");
        fetched.Age.Should().Be(24);
        fetched.Tags.Should().Equal("tall");
        // No photos in the store, so the derived Main photo id is null.
        fetched.MainPhotoId.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_derives_MainPhotoId_from_photos_table()
    {
        var created = await NewRepo().CreateAsync(new Donor { Name = "NIKITA", DonorType = DonorType.Sperm });

        // Seed photos directly: a Gallery photo and two Main photos with differing OrderIndex.
        var ctx = CreateContext();
        ctx.Photos.AddRange(
            new PhotoRow { Id = "g1", DonorId = created.Id, Category = PhotoCategory.Gallery, OrderIndex = 0 },
            new PhotoRow { Id = "m2", DonorId = created.Id, Category = PhotoCategory.Main, OrderIndex = 5 },
            new PhotoRow { Id = "m1", DonorId = created.Id, Category = PhotoCategory.Main, OrderIndex = 1 });
        await ctx.SaveChangesAsync();

        var fetched = await NewRepo().GetByIdAsync(created.Id);
        // Lowest OrderIndex Main photo wins.
        fetched!.MainPhotoId.Should().Be("m1");
    }

    [Fact]
    public async Task ListAsync_derives_MainPhotoId_per_donor()
    {
        var repo = NewRepo();
        var a = await repo.CreateAsync(new Donor { Name = "A", DonorType = DonorType.Sperm });
        var b = await repo.CreateAsync(new Donor { Name = "B", DonorType = DonorType.Sperm });

        var ctx = CreateContext();
        ctx.Photos.AddRange(
            new PhotoRow { Id = "a-main", DonorId = a.Id, Category = PhotoCategory.Main, OrderIndex = 0 },
            new PhotoRow { Id = "b-gallery", DonorId = b.Id, Category = PhotoCategory.Gallery, OrderIndex = 0 });
        await ctx.SaveChangesAsync();

        var page = await NewRepo().ListAsync(new DonorFilter(), DonorSort.Default, new PageRequest(1, 10));
        page.Items.Single(d => d.Id == a.Id).MainPhotoId.Should().Be("a-main");
        // B has only a Gallery photo, so no Main photo is derived.
        page.Items.Single(d => d.Id == b.Id).MainPhotoId.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_returns_null_when_missing()
    {
        (await NewRepo().GetByIdAsync("nope")).Should().BeNull();
    }

    [Fact]
    public async Task ListAsync_filters_by_type_and_search_with_real_total()
    {
        var repo = NewRepo();
        await repo.CreateAsync(new Donor { Name = "NIKITA", DonorType = DonorType.Sperm });
        await repo.CreateAsync(new Donor { Name = "MARIA",  DonorType = DonorType.Egg });
        await repo.CreateAsync(new Donor { Name = "NICK",   DonorType = DonorType.Sperm });

        var page = await NewRepo().ListAsync(
            new DonorFilter { Search = "ni", DonorType = DonorType.Sperm },
            DonorSort.Default,
            new PageRequest(1, 10));

        page.Items.Select(d => d.Name).Should().BeEquivalentTo(new[] { "NIKITA", "NICK" });
        page.Total.Should().Be(2);
        page.PageNumber.Should().Be(1);
        page.PageSize.Should().Be(10);
    }

    [Fact]
    public async Task ListAsync_filters_by_multivalue_scalar_field()
    {
        var repo = NewRepo();
        await repo.CreateAsync(new Donor { Name = "A", DonorType = DonorType.Sperm, Eyes = "Green", Tags = new[] { "tall" } });
        await repo.CreateAsync(new Donor { Name = "B", DonorType = DonorType.Sperm, Eyes = "Blue",  Tags = new[] { "short" } });
        await repo.CreateAsync(new Donor { Name = "C", DonorType = DonorType.Sperm, Eyes = "Brown", Tags = new[] { "tall", "fit" } });

        var byEyes = await NewRepo().ListAsync(
            new DonorFilter { Eyes = new[] { "Green", "Blue" } }, DonorSort.Default, new PageRequest(1, 10));
        byEyes.Items.Select(d => d.Name).Should().BeEquivalentTo(new[] { "A", "B" });

        // NOTE: the Tags filter (`d.Tags.Any(t => values.Contains(t))`) is a Postgres `text[]`
        // overlap that the EF InMemory provider cannot translate. It is intentionally NOT
        // asserted here — array-overlap is provider-specific and only validated against a real
        // Postgres (see delivery report). Testing it via InMemory would prove nothing about the
        // actual SQL anyway. The scalar multi-value path (Eyes -> `= ANY`) is covered above.
    }

    [Fact]
    public async Task ListAsync_sorts_and_paginates()
    {
        var repo = NewRepo();
        await repo.CreateAsync(new Donor { Name = "A", DonorType = DonorType.Sperm, Age = 20 });
        await repo.CreateAsync(new Donor { Name = "B", DonorType = DonorType.Sperm, Age = 40 });
        await repo.CreateAsync(new Donor { Name = "C", DonorType = DonorType.Sperm, Age = 30 });

        var page1 = await NewRepo().ListAsync(
            new DonorFilter(),
            new DonorSort(DonorSortField.Age, SortOrder.Asc),
            new PageRequest(1, 2));

        page1.Items.Select(d => d.Age).Should().Equal(20, 30);
        page1.Total.Should().Be(3);
    }

    [Fact]
    public async Task UpdateAsync_updates_existing_and_returns_it()
    {
        var created = await NewRepo().CreateAsync(new Donor { Name = "Old", DonorType = DonorType.Sperm, Age = 1 });

        var updated = await NewRepo().UpdateAsync(created.Id, new Donor
        {
            Name = "New", DonorType = DonorType.Sperm, Age = 42, Tags = new[] { "x" },
        });

        updated.Should().NotBeNull();
        updated!.Name.Should().Be("New");
        updated.Age.Should().Be(42);
        updated.Tags.Should().Equal("x");

        var fetched = await NewRepo().GetByIdAsync(created.Id);
        fetched!.Name.Should().Be("New");
    }

    [Fact]
    public async Task UpdateAsync_returns_null_when_missing()
    {
        (await NewRepo().UpdateAsync("nope", new Donor { Name = "X", DonorType = DonorType.Egg }))
            .Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_removes_and_reports_bool()
    {
        var created = await NewRepo().CreateAsync(new Donor { Name = "Z", DonorType = DonorType.Sperm });

        (await NewRepo().DeleteAsync(created.Id)).Should().BeTrue();
        (await NewRepo().GetByIdAsync(created.Id)).Should().BeNull();
        (await NewRepo().DeleteAsync(created.Id)).Should().BeFalse();
    }
}
