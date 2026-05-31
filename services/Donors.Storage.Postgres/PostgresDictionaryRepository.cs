using Donors.Shared.Storage.Abstractions;
using Donors.Shared.Storage.Models;
using Microsoft.EntityFrameworkCore;

namespace Donors.Storage.Postgres;

public sealed class PostgresDictionaryRepository : IDictionaryRepository
{
    private readonly DonorsDbContext _db;
    public PostgresDictionaryRepository(DonorsDbContext db) => _db = db;

    public async Task<IReadOnlyList<DictionaryEntry>> GetAllAsync(CancellationToken ct = default)
    {
        var rows = await _db.DictionaryEntries
            .AsNoTracking()
            .OrderBy(r => r.Key)
            .ThenBy(r => r.SortOrder)
            .ToListAsync(ct);

        return rows.Select(r => new DictionaryEntry
        {
            Id = r.Id,
            Key = r.Key,
            Value = r.Value,
            Code = r.Code,
            SortOrder = r.SortOrder,
        }).ToList();
    }
}
