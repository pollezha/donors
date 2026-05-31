using Donors.Dictionaries.Dto;
using Donors.Shared.Storage.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Donors.Dictionaries.Controllers;

[ApiController, Route("api/dictionaries"), Authorize]
public sealed class DictionariesController : ControllerBase
{
    private readonly IDictionaryRepository _repo;
    public DictionariesController(IDictionaryRepository repo) => _repo = repo;

    /// <summary>Returns all dictionaries keyed by dictionary key.</summary>
    [HttpGet]
    public async Task<ActionResult<Dictionary<string, DictionaryEntryDto[]>>> GetAll(CancellationToken ct)
    {
        var entries = await _repo.GetAllAsync(ct);
        var grouped = entries
            .GroupBy(e => e.Key)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(e => e.SortOrder).Select(DictionaryEntryDto.FromDomain).ToArray());
        return Ok(grouped);
    }

    /// <summary>Returns all entries for a single dictionary key. Returns empty array for unknown keys.</summary>
    [HttpGet("{key}")]
    public async Task<ActionResult<DictionaryEntryDto[]>> GetByKey(string key, CancellationToken ct)
    {
        var entries = await _repo.GetAllAsync(ct);
        var result = entries
            .Where(e => string.Equals(e.Key, key, StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.SortOrder)
            .Select(DictionaryEntryDto.FromDomain)
            .ToArray();
        return Ok(result);
    }
}
