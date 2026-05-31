using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace Donors.Storage.Postgres;

public sealed class DonorsDbContext : DbContext
{
    public DonorsDbContext(DbContextOptions<DonorsDbContext> options) : base(options) { }

    public DbSet<DonorRow> Donors => Set<DonorRow>();
    public DbSet<PhotoRow> Photos => Set<PhotoRow>();
    public DbSet<DictionaryRow> DictionaryEntries => Set<DictionaryRow>();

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

        var photo = modelBuilder.Entity<PhotoRow>();
        photo.ToTable("photos");
        photo.HasKey(p => p.Id);
        photo.Property(p => p.Id).HasMaxLength(64);
        photo.Property(p => p.DonorId).IsRequired().HasMaxLength(64);
        photo.Property(p => p.Category).HasConversion<int>();
        photo.HasIndex(p => p.DonorId);

        var dict = modelBuilder.Entity<DictionaryRow>();
        dict.ToTable("dictionary_entries");
        dict.HasKey(d => new { d.Key, d.Value });
        dict.Property(d => d.Key).HasMaxLength(32);
        dict.Property(d => d.Value).HasMaxLength(128);
        dict.Property(d => d.Code).HasMaxLength(8).IsRequired(false);
        dict.HasIndex(d => d.Key);
        dict.HasData(BuildSeedData());
    }

    private static DictionaryRow[] BuildSeedData()
    {
        var rows = new List<DictionaryRow>();

        // eyes
        var eyes = new[] { "Amber", "Blue", "Brown", "Green", "Grey", "Hazel", "Black" };
        for (var i = 0; i < eyes.Length; i++)
            rows.Add(new DictionaryRow { Key = "eyes", Value = eyes[i], Code = null, SortOrder = i });

        // hair
        var hair = new[] { "Black", "Blonde", "Brown", "Brunette", "Auburn", "Red", "Chestnut", "Grey", "White", "Bald" };
        for (var i = 0; i < hair.Length; i++)
            rows.Add(new DictionaryRow { Key = "hair", Value = hair[i], Code = null, SortOrder = i });

        // blood
        var blood = new[] { "A(1)+", "A(2)+", "B(3)+", "AB(4)+", "A(1)-", "A(2)-", "B(3)-", "AB(4)-" };
        for (var i = 0; i < blood.Length; i++)
            rows.Add(new DictionaryRow { Key = "blood", Value = blood[i], Code = null, SortOrder = i });

        // country — derive from ISO-3166-1 alpha-2 via RegionInfo
        var countryCodes = new[]
        {
            "AF","AL","DZ","AD","AO","AG","AR","AM","AU","AT","AZ","BS","BH","BD","BB","BY","BE","BZ","BJ","BT",
            "BO","BA","BW","BR","BN","BG","BF","BI","CV","KH","CM","CA","CF","TD","CL","CN","CO","KM","CG","CD",
            "CR","HR","CU","CY","CZ","DK","DJ","DM","DO","EC","EG","SV","GQ","ER","EE","SZ","ET","FJ","FI","FR",
            "GA","GM","GE","DE","GH","GR","GD","GT","GN","GW","GY","HT","HN","HU","IS","IN","ID","IR","IQ","IE",
            "IL","IT","JM","JP","JO","KZ","KE","KI","KW","KG","LA","LV","LB","LS","LR","LY","LI","LT","LU","MG",
            "MW","MY","MV","ML","MT","MH","MR","MU","MX","FM","MD","MC","MN","ME","MA","MZ","MM","NA","NR","NP",
            "NL","NZ","NI","NE","NG","NO","OM","PK","PW","PA","PG","PY","PE","PH","PL","PT","QA","RO","RU","RW",
            "KN","LC","VC","WS","SM","ST","SA","SN","RS","SC","SL","SG","SK","SI","SB","SO","ZA","SS","ES","LK",
            "SD","SR","SE","CH","SY","TW","TJ","TZ","TH","TL","TG","TO","TT","TN","TR","TM","TV","UG","UA","AE",
            "GB","US","UY","UZ","VU","VE","VN","YE","ZM","ZW"
        };

        var countryIndex = 0;
        foreach (var cc in countryCodes)
        {
            try
            {
                var region = new RegionInfo(cc);
                rows.Add(new DictionaryRow
                {
                    Key = "country",
                    Value = region.EnglishName,
                    Code = cc,
                    SortOrder = countryIndex++,
                });
            }
            catch
            {
                // skip invalid codes
            }
        }

        return rows.ToArray();
    }
}
