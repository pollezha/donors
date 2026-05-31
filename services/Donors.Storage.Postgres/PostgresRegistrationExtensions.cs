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

    /// <summary>Applies EF migrations (creates/upgrades the schema on first run). Every service
    /// (Cards, Photos, Dictionaries) calls this on startup against the SAME database and they can
    /// start concurrently, so a Postgres session-level advisory lock serializes the migration:
    /// the first holder migrates while the others block, then they acquire the lock and find
    /// nothing pending. Without it, parallel Migrate() calls race on the same DDL (e.g. two
    /// processes both run the same DROP INDEX) and one crashes with "... does not exist".</summary>
    public static void MigrateDonorsDb(this IServiceProvider services)
    {
        // Arbitrary app-wide key; every service must use the same value.
        const long migrationLockKey = 0x0D04D1C7;

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DonorsDbContext>();
        var conn = db.Database.GetDbConnection();
        conn.Open();
        try
        {
            using (var lockCmd = conn.CreateCommand())
            {
                lockCmd.CommandText = $"SELECT pg_advisory_lock({migrationLockKey});";
                lockCmd.ExecuteNonQuery();
            }
            // Migrate() reuses this already-open connection, so the session-scoped advisory
            // lock is held for the entire migration.
            db.Database.Migrate();
        }
        finally
        {
            using (var unlockCmd = conn.CreateCommand())
            {
                unlockCmd.CommandText = $"SELECT pg_advisory_unlock({migrationLockKey});";
                unlockCmd.ExecuteNonQuery();
            }
            conn.Close();
        }
    }
}
