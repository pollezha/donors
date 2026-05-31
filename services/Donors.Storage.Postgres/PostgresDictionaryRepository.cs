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
            .Join(
                _db.Dictionaries.AsNoTracking(),
                e => e.DictionaryId,
                g => g.Id,
                (e, g) => new { Entry = e, GroupKey = g.Key })
            .OrderBy(x => x.GroupKey)
            .ThenBy(x => x.Entry.SortOrder)
            .ToListAsync(ct);

        return rows.Select(x => new DictionaryEntry
        {
            Id = x.Entry.Id,
            Key = x.GroupKey,
            Value = x.Entry.Value,
            Code = x.Entry.Code,
            SortOrder = x.Entry.SortOrder,
        }).ToList();
    }
}
