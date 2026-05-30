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
}
