using Donors.Cards.Dto;
using Donors.Shared.Storage.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Donors.Cards.Controllers;

[ApiController, Route("api/cards"), Authorize]
public sealed class CardsController : ControllerBase
{
    private readonly IDonorRepository _repo;
    public CardsController(IDonorRepository repo) => _repo = repo;

    [HttpGet("{id}")]
    public async Task<ActionResult<CardDto>> Get(string id, CancellationToken ct)
    {
        var d = await _repo.GetByIdAsync(id, ct);
        return d is null ? NotFound() : Ok(CardDto.FromDomain(d));
    }
}
