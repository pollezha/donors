using Donors.Shared.Storage.Abstractions;
using Donors.Shared.Storage.Models;
using Donors.Storage.Postgres.Blob;
using Microsoft.EntityFrameworkCore;

namespace Donors.Storage.Postgres;

public sealed class PostgresPhotoRepository : IPhotoRepository
{
    private readonly DonorsDbContext _db;
    private readonly IPhotoBlobStore _blob;

    public PostgresPhotoRepository(DonorsDbContext db, IPhotoBlobStore blob)
    {
        _db = db;
        _blob = blob;
    }

    public async Task<IReadOnlyList<Photo>> GetByDonorAsync(string donorId, CancellationToken ct = default)
    {
        var rows = await _db.Photos.AsNoTracking()
            .Where(p => p.DonorId == donorId)
            .OrderBy(p => p.OrderIndex)
            .ToListAsync(ct);
        return rows.Select(PostgresPhotoMapper.ToDomain).ToArray();
    }

    public async Task<Photo?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var row = await _db.Photos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        return row is null ? null : PostgresPhotoMapper.ToDomain(row);
    }

    public async Task<Photo> UploadAsync(string donorId, PhotoCategory category, int orderIndex,
        Stream content, string fileName, string contentType, CancellationToken ct = default)
    {
        var id = Guid.NewGuid().ToString();
        var blobKey = id + Path.GetExtension(fileName);   // "{guid}.jpg" (ext may be empty)
        await _blob.SaveAsync(blobKey, content, ct);

        var row = new PhotoRow
        {
            Id = id,
            DonorId = donorId,
            Category = category,
            OrderIndex = orderIndex,
            ContentType = contentType,
            FileName = fileName,
            BlobKey = blobKey,
            CreatedAt = DateTime.UtcNow,
        };
        _db.Photos.Add(row);
        await _db.SaveChangesAsync(ct);
        return PostgresPhotoMapper.ToDomain(row);
    }

    public async Task<Stream?> OpenContentAsync(string id, CancellationToken ct = default)
    {
        var row = await _db.Photos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        return row is null ? null : await _blob.OpenAsync(row.BlobKey, ct);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        var row = await _db.Photos.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (row is null) return false;
        await _blob.DeleteAsync(row.BlobKey, ct);
        _db.Photos.Remove(row);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
