namespace Donors.Shared.Storage.Models;

public sealed record Donor
{
    public string Id { get; init; } = string.Empty;
    public int? ExternalId { get; init; }
    public string Name { get; init; } = string.Empty;
    public DonorType DonorType { get; init; }
    public string? Gender { get; init; }
    public int? Age { get; init; }
    public string? AgeGroup { get; init; }
    public int? Height { get; init; }
    public string? HeightGroup { get; init; }
    public string? Blood { get; init; }
    public string? Eyes { get; init; }
    public string? Hair { get; init; }
    public string? Passport { get; init; }
    public string? Location { get; init; }
    public string? MoreInformation { get; init; }
    public string? Analysis { get; init; }
    public string? AMH { get; init; }
    public string? Eggs { get; init; }
    public IReadOnlyList<string> Tags { get; init; } = Array.Empty<string>();
    public string? Price { get; init; }
    public string? Source { get; init; }
    public string? Contacts { get; init; }
    public string? Notes { get; init; }
    public string? OwnerNotes { get; init; }
    public string? VideoUrl { get; init; }
    public IReadOnlyList<string> PhotoIds { get; init; } = Array.Empty<string>();
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
