using Donors.Shared.Storage.Models;

namespace Donors.Cards.Dto;

public sealed record CardDto(
    string Id, int? ExternalId, string Name, DonorType DonorType,
    string? Gender, int? Age, string? AgeGroup, int? Height, string? HeightGroup,
    string? Blood, string? Eyes, string? Hair, string? Passport, string? Location,
    string? MoreInformation, string? Analysis, string? AMH, string? Eggs,
    IReadOnlyList<string> Tags, string? Price, string? Source, string? Contacts,
    string? Notes, string? OwnerNotes, string? VideoUrl,
    IReadOnlyList<string> PhotoIds, DateTime CreatedAt, DateTime UpdatedAt)
{
    public static CardDto FromDomain(Donor d) => new(
        d.Id, d.ExternalId, d.Name, d.DonorType,
        d.Gender, d.Age, d.AgeGroup, d.Height, d.HeightGroup,
        d.Blood, d.Eyes, d.Hair, d.Passport, d.Location,
        d.MoreInformation, d.Analysis, d.AMH, d.Eggs,
        d.Tags, d.Price, d.Source, d.Contacts,
        d.Notes, d.OwnerNotes, d.VideoUrl,
        d.PhotoIds, d.CreatedAt, d.UpdatedAt);
}
