using Donors.Shared.Storage.Abstractions;
using Donors.Shared.Storage.Models;

namespace Donors.Photos.Tests;

public sealed class InMemoryPhotoRepository : IPhotoRepository
{
    public readonly Dictionary<string, Photo> Store = new();
    public readonly Dictionary<string, byte[]> Bytes = new();
    private int _seq;

    public Task<IReadOnlyList<Photo>> GetByDonorAsync(string donorId, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<Photo>>(
            Store.Values.Where(p => p.DonorId == donorId).OrderBy(p => p.OrderIndex).ToArray());

    public Task<Photo?> GetByIdAsync(string id, CancellationToken ct = default)
        => Task.FromResult(Store.TryGetValue(id, out var p) ? p : null);

    public async Task<Photo> UploadAsync(string donorId, PhotoCategory category, int orderIndex,
        Stream content, string fileName, string contentType, CancellationToken ct = default)
    {
        var id = $"recP{++_seq}";
        using var ms = new MemoryStream();
        await content.CopyToAsync(ms, ct);
        Bytes[id] = ms.ToArray();
        var p = new Photo
        {
            Id = id, DonorId = donorId, Category = category, OrderIndex = orderIndex,
            Url = $"http://test/{id}", ContentType = contentType, CreatedAt = DateTime.UtcNow,
        };
        Store[id] = p;
        return p;
    }

    public Task<Stream?> OpenContentAsync(string id, CancellationToken ct = default)
        => Task.FromResult<Stream?>(Bytes.TryGetValue(id, out var b) ? new MemoryStream(b) : null);

    public Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        Bytes.Remove(id);
        return Task.FromResult(Store.Remove(id));
    }
}
