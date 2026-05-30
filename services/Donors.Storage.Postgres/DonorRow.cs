using Donors.Shared.Storage.Models;

namespace Donors.Storage.Postgres;

/// <summary>EF entity for the `donors` table. Mutable POCO kept separate from the
/// immutable domain <see cref="Donor"/> record so EF concerns never leak into the domain.</summary>
public sealed class DonorRow
{
    public string Id { get; set; } = string.Empty;
    public int? ExternalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DonorType DonorType { get; set; }
    public string? Gender { get; set; }
    public int? Age { get; set; }
    public string? AgeGroup { get; set; }
    public int? Height { get; set; }
    public string? HeightGroup { get; set; }
    public string? Blood { get; set; }
    public string? Eyes { get; set; }
    public string? Hair { get; set; }
    public string? Passport { get; set; }
    public string? Location { get; set; }
    public string? MoreInformation { get; set; }
    public string? Analysis { get; set; }
    public string? AMH { get; set; }
    public string? Eggs { get; set; }
    public List<string> Tags { get; set; } = new();
    public string? Price { get; set; }
    public string? Source { get; set; }
    public string? Contacts { get; set; }
    public string? Notes { get; set; }
    public string? OwnerNotes { get; set; }
    public string? VideoUrl { get; set; }
    public List<string> PhotoIds { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
