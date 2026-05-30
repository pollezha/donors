using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Donors.Storage.Postgres;

/// <summary>Lets `dotnet ef migrations add` construct the context without a running DB
/// or a startup project. The connection string is a design-time placeholder only.</summary>
public sealed class DonorsDbContextFactory : IDesignTimeDbContextFactory<DonorsDbContext>
{
    public DonorsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DonorsDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=donors;Username=donors;Password=${POSTGRES_PASSWORD}")
            .Options;
        return new DonorsDbContext(options);
    }
}
