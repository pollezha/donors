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

    public Task<Page<Donor>> ListAsync(DonorFilter filter, DonorSort sort, PageRequest page, CancellationToken ct = default)
        => throw new NotImplementedException();
    public Task<Donor?> UpdateAsync(string id, Donor donor, CancellationToken ct = default)
        => throw new NotImplementedException();
    public Task<bool> DeleteAsync(string id, CancellationToken ct = default)
        => throw new NotImplementedException();
}
