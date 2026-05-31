using Donors.Storage.Postgres;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Donors.Storage.Postgres.Tests;

public class PostgresRegistrationExtensionsTests
{
    private static IConfiguration Config(params (string Key, string Value)[] pairs)
        => new ConfigurationBuilder()
            .AddInMemoryCollection(pairs.ToDictionary(p => p.Key, p => (string?)p.Value))
            .Build();

    [Fact]
    public void AddPostgresPhotoStorage_throws_when_blob_path_missing()
    {
        var cfg = Config(
            ("ConnectionStrings:Donors", "Host=localhost;Database=donors;Username=u;Password=p"),
            ("Storage:Blob:Provider", "Local"));

        var act = () => new ServiceCollection().AddPostgresPhotoStorage(cfg);

        act.Should().Throw<InvalidOperationException>().WithMessage("*Storage:Blob:LocalPath*");
    }

    [Fact]
    public void AddPostgresPhotoStorage_throws_NotSupported_for_unknown_blob_provider()
    {
        var cfg = Config(
            ("ConnectionStrings:Donors", "Host=localhost;Database=donors;Username=u;Password=p"),
            ("Storage:Blob:Provider", "S3"));

        var act = () => new ServiceCollection().AddPostgresPhotoStorage(cfg);

        act.Should().Throw<NotSupportedException>().WithMessage("*S3*");
    }

    [Fact]
    public void AddPostgresPhotoStorage_throws_when_connection_string_missing()
    {
        var cfg = Config(("Storage:Blob:Provider", "Local"));

        var act = () => new ServiceCollection().AddPostgresPhotoStorage(cfg);

        act.Should().Throw<InvalidOperationException>().WithMessage("*ConnectionStrings:Donors*");
    }
}
