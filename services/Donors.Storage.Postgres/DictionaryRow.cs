namespace Donors.Storage.Postgres;

/// <summary>EF entity for the `dictionary_entries` table (a single value).
/// Primary key: Id (Guid). FK DictionaryId → dictionaries.Id.
/// Unique indexes on (DictionaryId, Code) and (DictionaryId, Value).</summary>
public sealed class DictionaryRow
{
    public Guid Id { get; set; }
    public Guid DictionaryId { get; set; }
    public string Value { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int SortOrder { get; set; }
}
