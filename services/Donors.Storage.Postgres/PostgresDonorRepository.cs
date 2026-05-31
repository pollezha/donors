using Donors.Shared.Storage.Abstractions;
using Donors.Shared.Storage.Filters;
using Donors.Shared.Storage.Models;
using Microsoft.EntityFrameworkCore;

namespace Donors.Storage.Postgres;

public sealed class PostgresDonorRepository : IDonorRepository
{
    private readonly DonorsDbContext _db;
    public PostgresDonorRepository(DonorsDbContext db) => _db = db;

    public async Task<Donor?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var row = await _db.Donors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);
        if (row is null) return null;
        var donor = PostgresDonorMapper.ToDomain(row);
        var mainByDonor = await GetMainPhotoIdsAsync(new[] { row.Id }, ct);
        return mainByDonor.TryGetValue(row.Id, out var mainId)
            ? donor with { MainPhotoId = mainId }
            : donor;
    }

    /// <summary>The catalog card shows the Main photo. It is not stored on the donor row; it is
    /// derived from the photos table — the Category=Main photo with the lowest OrderIndex per donor.</summary>
    private async Task<Dictionary<string, string>> GetMainPhotoIdsAsync(
        IReadOnlyCollection<string> donorIds, CancellationToken ct)
    {
        if (donorIds.Count == 0) return new();
        var mains = await _db.Photos.AsNoTracking()
            .Where(p => donorIds.Contains(p.DonorId) && p.Category == PhotoCategory.Main)
            .OrderBy(p => p.OrderIndex)
            .Select(p => new { p.DonorId, p.Id })
            .ToListAsync(ct);
        return mains
            .GroupBy(x => x.DonorId)
            .ToDictionary(g => g.Key, g => g.First().Id);
    }

    public async Task<Donor> CreateAsync(Donor donor, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var row = PostgresDonorMapper.ToRow(donor);
        row.Id = Guid.NewGuid().ToString();
        row.CreatedAt = now;
        row.UpdatedAt = now;
        _db.Donors.Add(row);
        await _db.SaveChangesAsync(ct);
        return PostgresDonorMapper.ToDomain(row);
    }

    public async Task<Page<Donor>> ListAsync(DonorFilter filter, DonorSort sort, PageRequest page, CancellationToken ct = default)
    {
        IQueryable<DonorRow> q = _db.Donors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var s = filter.Search.ToLower();
            q = q.Where(d => d.Name.ToLower().Contains(s));
        }
        if (filter.DonorType is { } dt) q = q.Where(d => d.DonorType == dt);

        if (filter.AgeGroups is { Count: > 0 } ag) q = q.Where(d => d.AgeGroup != null && ag.Contains(d.AgeGroup));
        if (filter.HeightGroups is { Count: > 0 } hg) q = q.Where(d => d.HeightGroup != null && hg.Contains(d.HeightGroup));
        if (filter.Blood is { Count: > 0 } bl) q = q.Where(d => d.Blood != null && bl.Contains(d.Blood));
        if (filter.Eyes is { Count: > 0 } ey) q = q.Where(d => d.Eyes != null && ey.Contains(d.Eyes));
        if (filter.Hair is { Count: > 0 } ha) q = q.Where(d => d.Hair != null && ha.Contains(d.Hair));
        if (filter.Passport is { Count: > 0 } pa) q = q.Where(d => d.Passport != null && pa.Contains(d.Passport));
        if (filter.Location is { Count: > 0 } lo) q = q.Where(d => d.Location != null && lo.Contains(d.Location));
        if (filter.Tags is { Count: > 0 } tg) q = q.Where(d => d.Tags.Any(t => tg.Contains(t)));

        var total = await q.CountAsync(ct);

        q = (sort.Field, sort.Order) switch
        {
            (DonorSortField.CreatedAt, SortOrder.Asc) => q.OrderBy(d => d.CreatedAt),
            (DonorSortField.CreatedAt, SortOrder.Desc) => q.OrderByDescending(d => d.CreatedAt),
            (DonorSortField.Age, SortOrder.Asc) => q.OrderBy(d => d.Age),
            (DonorSortField.Age, SortOrder.Desc) => q.OrderByDescending(d => d.Age),
            (DonorSortField.Height, SortOrder.Asc) => q.OrderBy(d => d.Height),
            (DonorSortField.Height, SortOrder.Desc) => q.OrderByDescending(d => d.Height),
            (DonorSortField.Name, SortOrder.Asc) => q.OrderBy(d => d.Name),
            (DonorSortField.Name, SortOrder.Desc) => q.OrderByDescending(d => d.Name),
            (_, SortOrder.Asc) => q.OrderBy(d => d.UpdatedAt),
            _ => q.OrderByDescending(d => d.UpdatedAt),
        };

        var rows = await q.Skip(page.Offset).Take(page.PageSize).ToListAsync(ct);
        var mainByDonor = await GetMainPhotoIdsAsync(rows.Select(r => r.Id).ToList(), ct);
        var items = rows
            .Select(r =>
            {
                var donor = PostgresDonorMapper.ToDomain(r);
                return mainByDonor.TryGetValue(r.Id, out var mainId)
                    ? donor with { MainPhotoId = mainId }
                    : donor;
            })
            .ToArray();
        return new Page<Donor>(items, page.Page, page.PageSize, total);
    }
    public async Task<Donor?> UpdateAsync(string id, Donor donor, CancellationToken ct = default)
    {
        var row = await _db.Donors.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (row is null) return null;

        var updated = PostgresDonorMapper.ToRow(donor);
        row.ExternalId = updated.ExternalId;
        row.Name = updated.Name;
        row.DonorType = updated.DonorType;
        row.Gender = updated.Gender;
        row.Age = updated.Age;
        row.AgeGroup = updated.AgeGroup;
        row.Height = updated.Height;
        row.HeightGroup = updated.HeightGroup;
        row.Blood = updated.Blood;
        row.Eyes = updated.Eyes;
        row.Hair = updated.Hair;
        row.Passport = updated.Passport;
        row.Location = updated.Location;
        row.MoreInformation = updated.MoreInformation;
        row.Analysis = updated.Analysis;
        row.AMH = updated.AMH;
        row.Eggs = updated.Eggs;
        row.Tags = updated.Tags;
        row.Price = updated.Price;
        row.Source = updated.Source;
        row.Contacts = updated.Contacts;
        row.Notes = updated.Notes;
        row.OwnerNotes = updated.OwnerNotes;
        row.VideoUrl = updated.VideoUrl;
        row.UpdatedAt = DateTime.UtcNow;
        // Id and CreatedAt are preserved.

        await _db.SaveChangesAsync(ct);
        return PostgresDonorMapper.ToDomain(row);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        var row = await _db.Donors.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (row is null) return false;
        _db.Donors.Remove(row);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
