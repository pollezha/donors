using Donors.Shared.Storage.Models;

namespace Donors.Storage.Postgres;

public static class PostgresDonorMapper
{
    public static Donor ToDomain(DonorRow r) => new()
    {
        Id = r.Id,
        ExternalId = r.ExternalId,
        Name = r.Name,
        DonorType = r.DonorType,
        Gender = r.Gender,
        Age = r.Age,
        AgeGroup = r.AgeGroup,
        Height = r.Height,
        HeightGroup = r.HeightGroup,
        Blood = r.Blood,
        Eyes = r.Eyes,
        Hair = r.Hair,
        Passport = r.Passport,
        Location = r.Location,
        MoreInformation = r.MoreInformation,
        Analysis = r.Analysis,
        AMH = r.AMH,
        Eggs = r.Eggs,
        Tags = r.Tags.ToArray(),
        Price = r.Price,
        Source = r.Source,
        Contacts = r.Contacts,
        Notes = r.Notes,
        OwnerNotes = r.OwnerNotes,
        VideoUrl = r.VideoUrl,
        // MainPhotoId is enriched from the photos table by the repository on read.
        MainPhotoId = null,
        CreatedAt = r.CreatedAt,
        UpdatedAt = r.UpdatedAt,
    };

    public static DonorRow ToRow(Donor d) => new()
    {
        Id = d.Id,
        ExternalId = d.ExternalId,
        Name = d.Name,
        DonorType = d.DonorType,
        Gender = d.Gender,
        Age = d.Age,
        AgeGroup = d.AgeGroup,
        Height = d.Height,
        HeightGroup = d.HeightGroup,
        Blood = d.Blood,
        Eyes = d.Eyes,
        Hair = d.Hair,
        Passport = d.Passport,
        Location = d.Location,
        MoreInformation = d.MoreInformation,
        Analysis = d.Analysis,
        AMH = d.AMH,
        Eggs = d.Eggs,
        Tags = d.Tags.ToList(),
        Price = d.Price,
        Source = d.Source,
        Contacts = d.Contacts,
        Notes = d.Notes,
        OwnerNotes = d.OwnerNotes,
        VideoUrl = d.VideoUrl,
        CreatedAt = d.CreatedAt,
        UpdatedAt = d.UpdatedAt,
    };
}
