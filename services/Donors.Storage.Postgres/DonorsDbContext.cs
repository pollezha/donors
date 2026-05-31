using System.Globalization;
using Donors.Shared;
using Microsoft.EntityFrameworkCore;

namespace Donors.Storage.Postgres;

public sealed class DonorsDbContext : DbContext
{
    public DonorsDbContext(DbContextOptions<DonorsDbContext> options) : base(options) { }

    public DbSet<DonorRow> Donors => Set<DonorRow>();
    public DbSet<PhotoRow> Photos => Set<PhotoRow>();
    public DbSet<DictionaryGroupRow> Dictionaries => Set<DictionaryGroupRow>();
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

        var group = modelBuilder.Entity<DictionaryGroupRow>();
        group.ToTable("dictionaries");
        group.HasKey(g => g.Id);
        group.Property(g => g.Id).HasColumnType("uuid");
        group.Property(g => g.Key).HasMaxLength(32).IsRequired();
        group.Property(g => g.Title).HasMaxLength(64).IsRequired();
        group.HasIndex(g => g.Key).IsUnique();
        group.HasData(BuildGroupSeedData());

        var dict = modelBuilder.Entity<DictionaryRow>();
        dict.ToTable("dictionary_entries");
        dict.HasKey(d => d.Id);
        dict.Property(d => d.Id).HasColumnType("uuid");
        dict.Property(d => d.DictionaryId).HasColumnType("uuid").IsRequired();
        dict.Property(d => d.Value).HasMaxLength(128).IsRequired();
        dict.Property(d => d.Code).HasMaxLength(32).IsRequired();
        dict.HasOne<DictionaryGroupRow>()
            .WithMany()
            .HasForeignKey(d => d.DictionaryId)
            .OnDelete(DeleteBehavior.Restrict);
        dict.HasIndex(d => new { d.DictionaryId, d.Code }).IsUnique();
        dict.HasIndex(d => new { d.DictionaryId, d.Value }).IsUnique();
        dict.HasData(BuildSeedData());
    }

    /// <summary>The four dictionary groups (the parent registry). Deterministic ids
    /// from "dictionary|{key}" so they stay stable across migrations.</summary>
    private static readonly (string Key, string Title)[] Groups =
    {
        ("eyes", "Eye color"),
        ("hair", "Hair color"),
        ("blood", "Blood type"),
        ("country", "Country"),
    };

    internal static Guid GroupId(string key) => DeterministicGuid.Create($"dictionary|{key}");

    private static DictionaryGroupRow[] BuildGroupSeedData()
        => Groups
            .Select(g => new DictionaryGroupRow { Id = GroupId(g.Key), Key = g.Key, Title = g.Title })
            .ToArray();

    /// <summary>Slug rule: lowercase, strip parens, replace '+' with '-plus', replace trailing '-' with '-minus',
    /// replace spaces with '-'. Examples: "Green"→"green", "A(1)+"→"a1-plus", "AB(4)-"→"ab4-minus".</summary>
    internal static string ToSlug(string value)
    {
        var s = value.ToLowerInvariant();
        bool endsPlus  = s.EndsWith('+');
        bool endsMinus = s.EndsWith('-');
        // strip parens and sign chars
        s = s.Replace("(", "").Replace(")", "").TrimEnd('+', '-');
        if (endsPlus)  s += "-plus";
        if (endsMinus) s += "-minus";
        s = s.Replace(" ", "-");
        return s;
    }

    private static DictionaryRow[] BuildSeedData()
    {
        var rows = new List<DictionaryRow>();

        // eyes
        var eyes = new[] { "Amber", "Blue", "Brown", "Green", "Grey", "Hazel", "Black" };
        for (var i = 0; i < eyes.Length; i++)
        {
            var code = ToSlug(eyes[i]);
            rows.Add(new DictionaryRow
            {
                Id = DeterministicGuid.Create($"eyes|{code}"),
                DictionaryId = GroupId("eyes"),
                Value = eyes[i],
                Code = code,
                SortOrder = i,
            });
        }

        // hair
        var hair = new[] { "Black", "Blonde", "Brown", "Brunette", "Auburn", "Red", "Chestnut", "Grey", "White", "Bald" };
        for (var i = 0; i < hair.Length; i++)
        {
            var code = ToSlug(hair[i]);
            rows.Add(new DictionaryRow
            {
                Id = DeterministicGuid.Create($"hair|{code}"),
                DictionaryId = GroupId("hair"),
                Value = hair[i],
                Code = code,
                SortOrder = i,
            });
        }

        // blood
        var blood = new[] { "A(1)+", "A(2)+", "B(3)+", "AB(4)+", "A(1)-", "A(2)-", "B(3)-", "AB(4)-" };
        for (var i = 0; i < blood.Length; i++)
        {
            var code = ToSlug(blood[i]);
            rows.Add(new DictionaryRow
            {
                Id = DeterministicGuid.Create($"blood|{code}"),
                DictionaryId = GroupId("blood"),
                Value = blood[i],
                Code = code,
                SortOrder = i,
            });
        }

        // country — ISO-3166-1 alpha-2; Code is the 2-letter ISO code (lowercase slug)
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
                var slug = cc.ToLowerInvariant();
                rows.Add(new DictionaryRow
                {
                    Id = DeterministicGuid.Create($"country|{slug}"),
                    DictionaryId = GroupId("country"),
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
