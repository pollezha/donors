using Donors.Shared.Storage.Models;

namespace Donors.Cards.Dto;

public record CreateCardRequest(
    string Name, DonorType DonorType,
    int? ExternalId = null, string? Gender = null, int? Age = null, string? AgeGroup = null,
    int? Height = null, string? HeightGroup = null, string? Blood = null, string? Eyes = null,
    string? Hair = null, string? Passport = null, string? Location = null,
    string? MoreInformation = null, string? Analysis = null, string? AMH = null,
    string? Eggs = null, IReadOnlyList<string>? Tags = null, string? Price = null,
    string? Source = null, string? Contacts = null, string? Notes = null,
    string? OwnerNotes = null, string? VideoUrl = null,
    IReadOnlyList<string>? PhotoIds = null)
{
    public Donor ToDomain() => new()
    {
        Name = Name, DonorType = DonorType, ExternalId = ExternalId,
        Gender = Gender, Age = Age, AgeGroup = AgeGroup, Height = Height, HeightGroup = HeightGroup,
        Blood = Blood, Eyes = Eyes, Hair = Hair, Passport = Passport, Location = Location,
        MoreInformation = MoreInformation, Analysis = Analysis, AMH = AMH, Eggs = Eggs,
        Tags = Tags ?? Array.Empty<string>(),
        Price = Price, Source = Source, Contacts = Contacts, Notes = Notes,
        OwnerNotes = OwnerNotes, VideoUrl = VideoUrl,
        PhotoIds = PhotoIds ?? Array.Empty<string>(),
    };
}
