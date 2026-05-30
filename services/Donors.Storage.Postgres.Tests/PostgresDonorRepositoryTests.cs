using Donors.Shared.Storage.Filters;
using Donors.Shared.Storage.Models;
using Donors.Storage.Postgres;
using FluentAssertions;
using Xunit;

namespace Donors.Storage.Postgres.Tests;

public class PostgresDonorRepositoryTests : IClassFixture<PostgresContainerFixture>, IAsyncLifetime
{
    private readonly PostgresContainerFixture _fx;
    public PostgresDonorRepositoryTests(PostgresContainerFixture fx) => _fx = fx;

    public Task InitializeAsync() => _fx.ResetAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    private PostgresDonorRepository NewRepo() => new(_fx.CreateContext());

    [Fact]
    public async Task CreateAsync_then_GetByIdAsync_round_trips()
    {
        var created = await NewRepo().CreateAsync(new Donor
        {
            Name = "NIKITA", DonorType = DonorType.Sperm, Age = 24,
            Tags = new[] { "tall" }, PhotoIds = new[] { "p1" },
        });

        created.Id.Should().NotBeNullOrEmpty();
        created.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);

        var fetched = await NewRepo().GetByIdAsync(created.Id);
        fetched.Should().NotBeNull();
        fetched!.Name.Should().Be("NIKITA");
        fetched.Age.Should().Be(24);
        fetched.Tags.Should().Equal("tall");
        fetched.PhotoIds.Should().Equal("p1");
    }

    [Fact]
    public async Task GetByIdAsync_returns_null_when_missing()
    {
        (await NewRepo().GetByIdAsync("nope")).Should().BeNull();
    }
}
