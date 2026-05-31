namespace Donors.Storage.Postgres.Blob;

/// <summary>Stores photo bytes as files under a root directory. Keys must be bare file names
/// (the repository generates "{guid}{ext}") — anything with a path separator is rejected to
/// prevent directory traversal.</summary>
public sealed class LocalFilePhotoBlobStore : IPhotoBlobStore
{
    private readonly string _root;

    public LocalFilePhotoBlobStore(string rootPath)
    {
        if (string.IsNullOrWhiteSpace(rootPath))
            throw new ArgumentException("Blob root path is required.", nameof(rootPath));
        _root = rootPath;
        Directory.CreateDirectory(_root);
    }

    private string PathFor(string key)
    {
        if (string.IsNullOrWhiteSpace(key) || key == "." || key == ".." || key != Path.GetFileName(key))
            throw new ArgumentException($"Invalid blob key: '{key}'", nameof(key));
        return Path.Combine(_root, key);
    }

    public async Task SaveAsync(string key, Stream content, CancellationToken ct = default)
    {
        await using var file = File.Create(PathFor(key));
        await content.CopyToAsync(file, ct);
    }

    public Task<Stream?> OpenAsync(string key, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var path = PathFor(key);
        Stream? s = File.Exists(path) ? File.OpenRead(path) : null;
        return Task.FromResult(s);
    }

    public Task DeleteAsync(string key, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var path = PathFor(key);
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }
}
