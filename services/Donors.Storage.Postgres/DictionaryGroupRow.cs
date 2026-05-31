namespace Donors.Storage.Postgres;

/// <summary>EF entity for the `dictionaries` table (the parent group/registry).
/// Primary key: Id (Guid). Unique index on Key.</summary>
public sealed class DictionaryGroupRow
{
    public Guid Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}
