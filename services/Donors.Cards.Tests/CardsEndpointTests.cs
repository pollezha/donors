using System.Net;
using System.Net.Http.Json;
using Donors.Cards.Dto;
using Donors.Shared.Storage.Models;
using FluentAssertions;
using Xunit;

namespace Donors.Cards.Tests;

public class CardsEndpointTests : IClassFixture<CardsTestFixture>
{
    private readonly CardsTestFixture _fx;
    public CardsEndpointTests(CardsTestFixture fx) => _fx = fx;

    [Fact]
    public async Task GET_card_by_id_returns_dto()
    {
        _fx.Repo.Store["rec1"] = new Donor { Id = "rec1", Name = "X", DonorType = DonorType.Sperm };
        var c = _fx.CreateAuthorizedClient();

        var resp = await c.GetAsync("/api/cards/rec1");

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await resp.Content.ReadFromJsonAsync<CardDto>();
        dto!.Id.Should().Be("rec1");
        dto.Name.Should().Be("X");
    }

    [Fact]
    public async Task GET_card_by_id_returns_404_when_missing()
    {
        var c = _fx.CreateAuthorizedClient();
        var resp = await c.GetAsync("/api/cards/missing");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GET_card_returns_401_without_token()
    {
        var c = _fx.CreateClient();
        var resp = await c.GetAsync("/api/cards/anything");
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GET_cards_returns_page_filtered_by_type_and_search()
    {
        _fx.Repo.Store.Clear();
        _fx.Repo.Store["r1"] = new Donor { Id = "r1", Name = "NIKITA", DonorType = DonorType.Sperm };
        _fx.Repo.Store["r2"] = new Donor { Id = "r2", Name = "MARIA",  DonorType = DonorType.Egg };
        _fx.Repo.Store["r3"] = new Donor { Id = "r3", Name = "NICK",   DonorType = DonorType.Sperm };

        var c = _fx.CreateAuthorizedClient();
        var resp = await c.GetAsync("/api/cards?search=ni&type=Sperm&page=1&pageSize=10");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await resp.Content.ReadFromJsonAsync<PageEnvelope>();
        json!.Items.Select(x => x.Id).Should().BeEquivalentTo(new[] { "r1", "r3" });
        json.Page.Should().Be(1);
        json.PageSize.Should().Be(10);
    }

    [Fact]
    public async Task POST_card_creates_and_returns_201()
    {
        _fx.Repo.Store.Clear();
        var c = _fx.CreateAuthorizedClient();

        var resp = await c.PostAsJsonAsync("/api/cards", new
        {
            name = "NEW",
            donorType = "Egg",
            age = 27,
        });

        resp.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await resp.Content.ReadFromJsonAsync<CardDto>();
        dto!.Id.Should().NotBeNullOrEmpty();
        dto.Name.Should().Be("NEW");
        dto.DonorType.Should().Be(DonorType.Egg);
        resp.Headers.Location!.ToString().Should().EndWith($"/api/cards/{dto.Id}");
    }

    [Fact]
    public async Task PUT_card_updates_existing()
    {
        _fx.Repo.Store["r1"] = new Donor { Id = "r1", Name = "Old", DonorType = DonorType.Sperm };
        var c = _fx.CreateAuthorizedClient();

        var resp = await c.PutAsJsonAsync("/api/cards/r1", new { name = "New", donorType = "Sperm" });

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await resp.Content.ReadFromJsonAsync<CardDto>();
        dto!.Name.Should().Be("New");
    }

    [Fact]
    public async Task PUT_card_preserves_non_core_fields()
    {
        _fx.Repo.Store["rp"] = new Donor { Id = "rp", Name = "Old", DonorType = DonorType.Sperm, Age = 1 };
        var c = _fx.CreateAuthorizedClient();

        var resp = await c.PutAsJsonAsync("/api/cards/rp", new
        {
            name = "NewName",
            donorType = "Sperm",
            age = 42,
            photoIds = new[] { "recPhoto1", "recPhoto2" },
        });

        resp.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        var dto = await resp.Content.ReadFromJsonAsync<CardDto>();
        dto!.Name.Should().Be("NewName");
        dto.Age.Should().Be(42);
        dto.PhotoIds.Should().BeEquivalentTo(new[] { "recPhoto1", "recPhoto2" });
    }

    [Fact]
    public async Task PUT_card_returns_404_when_missing()
    {
        var c = _fx.CreateAuthorizedClient();
        var resp = await c.PutAsJsonAsync("/api/cards/missing", new { name = "X", donorType = "Egg" });
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_card_removes_and_returns_204()
    {
        _fx.Repo.Store["r1"] = new Donor { Id = "r1", Name = "X", DonorType = DonorType.Sperm };
        var c = _fx.CreateAuthorizedClient();

        var resp = await c.DeleteAsync("/api/cards/r1");
        resp.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _fx.Repo.Store.ContainsKey("r1").Should().BeFalse();
    }

    [Fact]
    public async Task DELETE_card_returns_404_when_missing()
    {
        var c = _fx.CreateAuthorizedClient();
        var resp = await c.DeleteAsync("/api/cards/missing");
        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private sealed record PageEnvelope(IReadOnlyList<CardDto> Items, int Page, int PageSize, int Total);
}
