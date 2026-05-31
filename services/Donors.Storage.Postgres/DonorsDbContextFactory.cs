using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Donors.Storage.Postgres;

/// <summary>Lets `dotnet ef migrations add` construct the context without a startup project.
/// The connection string comes from config: appsettings(.{env}).json or the
/// ConnectionStrings__Donors environment variable — never hardcoded. `migrations add` builds
/// from the model and does not open a connection; `database update` needs a real string.</summary>
public sealed class DonorsDbContextFactory : IDesignTimeDbContextFactory<DonorsDbContext>
{
    public DonorsDbContext CreateDbContext(string[] args)
    {
        var env = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Development";
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
        var conn = config.GetConnectionString("Donors")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:Donors is not configured. Set it in appsettings.Development.json " +
                "(copy from appsettings.Development.json.example) or via the ConnectionStrings__Donors " +
                "environment variable before running dotnet ef.");
        var options = new DbContextOptionsBuilder<DonorsDbContext>().UseNpgsql(conn).Options;
        return new DonorsDbContext(options);
    }
}
