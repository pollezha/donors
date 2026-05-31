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

    [HttpGet]
    public async Task<ActionResult<object>> List([FromQuery] CardListQuery q, CancellationToken ct)
    {
        static IReadOnlyList<string>? Split(string? csv) =>
            string.IsNullOrWhiteSpace(csv)
                ? null
                : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var filter = new Donors.Shared.Storage.Filters.DonorFilter
        {
            Search = q.Search,
            DonorType = q.Type,
            AgeGroups = Split(q.Age),
            HeightGroups = Split(q.Height),
            Blood = Split(q.Blood),
            Eyes = Split(q.Eyes),
            Hair = Split(q.Hair),
            Passport = Split(q.Passport),
            Location = Split(q.Location),
            Tags = Split(q.Tags),
        };
        var sortField = q.SortBy?.ToLowerInvariant() switch
        {
            "createdat" => Donors.Shared.Storage.Filters.DonorSortField.CreatedAt,
            "age" => Donors.Shared.Storage.Filters.DonorSortField.Age,
            "height" => Donors.Shared.Storage.Filters.DonorSortField.Height,
            "name" => Donors.Shared.Storage.Filters.DonorSortField.Name,
            _ => Donors.Shared.Storage.Filters.DonorSortField.UpdatedAt,
        };
        var sortOrder = string.Equals(q.Order, "asc", StringComparison.OrdinalIgnoreCase)
            ? Donors.Shared.Storage.Filters.SortOrder.Asc
            : Donors.Shared.Storage.Filters.SortOrder.Desc;
        var sort = new Donors.Shared.Storage.Filters.DonorSort(sortField, sortOrder);
        var pageReq = new Donors.Shared.Storage.Filters.PageRequest(q.Page, q.PageSize);

        var page = await _repo.ListAsync(filter, sort, pageReq, ct);
        return Ok(new
        {
            items = page.Items.Select(CardDto.FromDomain).ToArray(),
            page = page.PageNumber,
            pageSize = page.PageSize,
            total = page.Total,
        });
    }

    [HttpPost]
    public async Task<ActionResult<CardDto>> Create([FromBody] CreateCardRequest req, CancellationToken ct)
    {
        var saved = await _repo.CreateAsync(req.ToDomain(), ct);
        var dto = CardDto.FromDomain(saved);
        return Created($"/api/cards/{saved.Id}", dto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CardDto>> Update(string id, [FromBody] UpdateCardRequest req, CancellationToken ct)
    {
        var updated = await _repo.UpdateAsync(id, req.ToDomain(), ct);
        return updated is null ? NotFound() : Ok(CardDto.FromDomain(updated));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var ok = await _repo.DeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
}
