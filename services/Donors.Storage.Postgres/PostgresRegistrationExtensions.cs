using Donors.Shared.Storage.Abstractions;
using Donors.Storage.Postgres.Blob;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Donors.Storage.Postgres;

public static class PostgresRegistrationExtensions
{
    /// <summary>Registers the Postgres-backed IDonorRepository. Connection string from
    /// ConnectionStrings:Donors. Call MigrateDonorsDb(app.Services) on startup to create/upgrade schema.</summary>
    public static IServiceCollection AddPostgresDonorStorage(
        this IServiceCollection services, IConfiguration cfg)
    {
        var conn = cfg.GetConnectionString("Donors")
            ?? throw new InvalidOperationException("ConnectionStrings:Donors is required for Postgres storage.");
        services.AddDbContext<DonorsDbContext>(o => o.UseNpgsql(conn));
        services.AddScoped<IDonorRepository, PostgresDonorRepository>();
        return services;
    }

    /// <summary>Registers the Postgres-backed IPhotoRepository: metadata in Postgres,
    /// bytes via IPhotoBlobStore (Local now; S3 is a future seam selected by Storage:Blob:Provider).</summary>
    public static IServiceCollection AddPostgresPhotoStorage(
        this IServiceCollection services, IConfiguration cfg)
    {
        var conn = cfg.GetConnectionString("Donors")
            ?? throw new InvalidOperationException("ConnectionStrings:Donors is required for Postgres storage.");
        // Cards and Photos run as separate processes; each calls only one of
        // AddPostgresDonorStorage / AddPostgresPhotoStorage. If both were ever registered in
        // the same host, the second AddDbContext call would silently overwrite the first's options.
        services.AddDbContext<DonorsDbContext>(o => o.UseNpgsql(conn));

        var blobProvider = cfg["Storage:Blob:Provider"] ?? "Local";
        if (string.Equals(blobProvider, "Local", StringComparison.OrdinalIgnoreCase))
        {
            var root = cfg["Storage:Blob:LocalPath"]
                ?? throw new InvalidOperationException("Storage:Blob:LocalPath is required for the Local blob store.");
            services.AddSingleton<IPhotoBlobStore>(new LocalFilePhotoBlobStore(root));
        }
        else
        {
            throw new NotSupportedException(
                $"Blob provider '{blobProvider}' is not implemented yet (only 'Local').");
        }

        services.AddScoped<IPhotoRepository, PostgresPhotoRepository>();
        return services;
    }

    /// <summary>Registers the Postgres-backed IDictionaryRepository. Connection string from
    /// ConnectionStrings:Donors. Call MigrateDonorsDb(app.Services) on startup to create/upgrade schema.</summary>
    public static IServiceCollection AddPostgresDictionaryStorage(
        this IServiceCollection services, IConfiguration cfg)
    {
        var conn = cfg.GetConnectionString("Donors")
            ?? throw new InvalidOperationException("ConnectionStrings:Donors is required for Postgres storage.");
        services.AddDbContext<DonorsDbContext>(o => o.UseNpgsql(conn));
        services.AddScoped<IDictionaryRepository, PostgresDictionaryRepository>();
        return services;
    }

    /// <summary>Applies EF migrations (creates/upgrades the donors and photos tables on first run).
    /// Called by both Cards and Photos on startup.</summary>
    public static void MigrateDonorsDb(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<DonorsDbContext>().Database.Migrate();
    }
}
