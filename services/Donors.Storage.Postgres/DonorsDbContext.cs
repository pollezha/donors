using Microsoft.EntityFrameworkCore;

namespace Donors.Storage.Postgres;

public sealed class DonorsDbContext : DbContext
{
    public DonorsDbContext(DbContextOptions<DonorsDbContext> options) : base(options) { }

    public DbSet<DonorRow> Donors => Set<DonorRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var donor = modelBuilder.Entity<DonorRow>();
        donor.ToTable("donors");
        donor.HasKey(d => d.Id);
        donor.Property(d => d.Id).HasMaxLength(64);
        donor.Property(d => d.Name).IsRequired();
        // Tags and PhotoIds map to Postgres text[] automatically via Npgsql.
        donor.Property(d => d.DonorType).HasConversion<int>();
        donor.HasIndex(d => d.DonorType);
        donor.HasIndex(d => d.UpdatedAt);
    }
}
