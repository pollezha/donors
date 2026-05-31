using Donors.Storage.Postgres.Blob;
using FluentAssertions;
using Xunit;

namespace Donors.Storage.Postgres.Tests;

public class LocalFilePhotoBlobStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "donors-blob-tests", Guid.NewGuid().ToString());

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    [Fact]
    public async Task Save_then_Open_round_trips_bytes()
    {
        var store = new LocalFilePhotoBlobStore(_root);
        using (var input = new MemoryStream(new byte[] { 1, 2, 3 }))
            await store.SaveAsync("k1.jpg", input);

        await using var s = await store.OpenAsync("k1.jpg");
        s.Should().NotBeNull();
        using var ms = new MemoryStream();
        await s!.CopyToAsync(ms);
        ms.ToArray().Should().Equal(new byte[] { 1, 2, 3 });
    }

    [Fact]
    public async Task OpenAsync_returns_null_when_missing()
    {
        var store = new LocalFilePhotoBlobStore(_root);
        (await store.OpenAsync("nope.jpg")).Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_removes_the_file()
    {
        var store = new LocalFilePhotoBlobStore(_root);
        using (var input = new MemoryStream(new byte[] { 9 }))
            await store.SaveAsync("k2.jpg", input);

        await store.DeleteAsync("k2.jpg");
        (await store.OpenAsync("k2.jpg")).Should().BeNull();
    }

    [Fact]
    public async Task Rejects_keys_that_are_not_bare_file_names()
    {
        var store = new LocalFilePhotoBlobStore(_root);
        using var input = new MemoryStream(new byte[] { 1 });
        var act = async () => await store.SaveAsync("../escape.jpg", input);
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Theory]
    [InlineData("..")]
    [InlineData(".")]
    public async Task Rejects_dot_keys(string key)
    {
        var store = new LocalFilePhotoBlobStore(_root);
        using var input = new MemoryStream(new byte[] { 1 });
        var act = async () => await store.SaveAsync(key, input);
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task DeleteAsync_is_noop_when_missing()
    {
        var store = new LocalFilePhotoBlobStore(_root);
        var act = async () => await store.DeleteAsync("ghost.jpg");
        await act.Should().NotThrowAsync();
    }
}
