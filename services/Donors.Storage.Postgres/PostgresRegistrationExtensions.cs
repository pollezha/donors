using Donors.Shared.Storage.Abstractions;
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

    /// <summary>Applies EF migrations (creates the donors table on first run).</summary>
    public static void MigrateDonorsDb(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<DonorsDbContext>().Database.Migrate();
    }
}
