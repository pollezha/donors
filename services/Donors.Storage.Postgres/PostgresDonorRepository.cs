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
        return row is null ? null : PostgresDonorMapper.ToDomain(row);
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
        var items = rows.Select(PostgresDonorMapper.ToDomain).ToArray();
        return new Page<Donor>(items, page.Page, page.PageSize, total);
    }
    public Task<Donor?> UpdateAsync(string id, Donor donor, CancellationToken ct = default)
        => throw new NotImplementedException();
    public Task<bool> DeleteAsync(string id, CancellationToken ct = default)
        => throw new NotImplementedException();
}
