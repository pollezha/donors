using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Donors.Storage.Postgres;

/// <summary>Lets `dotnet ef migrations add` construct the context without a running DB
/// or a startup project. `migrations add` builds migrations from the model and never opens a
/// connection, so the design-time string carries no password. For `database update` against a
/// real DB, supply the full string (incl. password) via the ConnectionStrings__Donors env var.</summary>
public sealed class DonorsDbContextFactory : IDesignTimeDbContextFactory<DonorsDbContext>
{
    public DonorsDbContext CreateDbContext(string[] args)
    {
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__Donors")
            ?? "Host=localhost;Port=5432;Database=donors;Username=donors";
        var options = new DbContextOptionsBuilder<DonorsDbContext>()
            .UseNpgsql(conn)
            .Options;
        return new DonorsDbContext(options);
    }
}
