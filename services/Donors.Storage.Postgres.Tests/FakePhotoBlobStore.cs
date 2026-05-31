using Donors.Storage.Postgres.Blob;

namespace Donors.Storage.Postgres.Tests;

public sealed class FakePhotoBlobStore : IPhotoBlobStore
{
    public readonly Dictionary<string, byte[]> Store = new();

    public async Task SaveAsync(string key, Stream content, CancellationToken ct = default)
    {
        using var ms = new MemoryStream();
        await content.CopyToAsync(ms, ct);
        Store[key] = ms.ToArray();
    }

    public Task<Stream?> OpenAsync(string key, CancellationToken ct = default)
        => Task.FromResult<Stream?>(Store.TryGetValue(key, out var b) ? new MemoryStream(b) : null);

    public Task DeleteAsync(string key, CancellationToken ct = default)
    {
        Store.Remove(key);
        return Task.CompletedTask;
    }
}
