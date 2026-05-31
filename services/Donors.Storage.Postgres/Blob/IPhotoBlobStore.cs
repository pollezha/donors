namespace Donors.Storage.Postgres.Blob;

/// <summary>Stores raw photo bytes under an opaque key. Implementations: local filesystem
/// (dev) and, later, S3-compatible object storage (prod).</summary>
public interface IPhotoBlobStore
{
    Task SaveAsync(string key, Stream content, CancellationToken ct = default);
    Task<Stream?> OpenAsync(string key, CancellationToken ct = default);
    Task DeleteAsync(string key, CancellationToken ct = default);
}
