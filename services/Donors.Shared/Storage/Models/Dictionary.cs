namespace Donors.Shared.Storage.Models;

/// <summary>Immutable domain model for a dictionary group (the parent registry),
/// e.g. "Hair color". Each <see cref="DictionaryEntry"/> belongs to one group.</summary>
public sealed record Dictionary
{
    public Guid Id { get; init; }
    public string Key { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
}
