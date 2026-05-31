namespace Donors.Shared.Storage.Models;

/// <summary>Immutable domain model for a single dictionary entry.
/// Kept separate from the EF row so EF concerns never leak into the domain.</summary>
public sealed record DictionaryEntry
{
    public Guid Id { get; init; }
    public string Key { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string? Code { get; init; }
    public int SortOrder { get; init; }
}
