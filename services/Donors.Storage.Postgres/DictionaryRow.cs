namespace Donors.Storage.Postgres;

/// <summary>EF entity for the `dictionary_entries` table.
/// Primary key: Id (Guid). Unique indexes on (Key, Code) and (Key, Value).</summary>
public sealed class DictionaryRow
{
    public Guid Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int SortOrder { get; set; }
}
