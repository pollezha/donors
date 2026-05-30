using System.Text.Json;
using Donors.Shared.Storage.Models;

namespace Donors.Shared.Storage.Airtable;

public static class DonorMapper
{
    public static Donor FromAirtable(JsonElement record)
    {
        var id = record.GetProperty("id").GetString()!;
        var created = record.GetProperty("createdTime").GetDateTime().ToUniversalTime();
        var f = record.GetProperty("fields");

        string? Str(string name) =>
            f.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        int? Int(string name) =>
            f.TryGetProperty(name, out var v) && (v.ValueKind == JsonValueKind.Number)
                ? v.GetInt32()
                : null;
        IReadOnlyList<string> StrArr(string name)
        {
            if (!f.TryGetProperty(name, out var v) || v.ValueKind != JsonValueKind.Array)
                return Array.Empty<string>();
            var list = new List<string>(v.GetArrayLength());
            foreach (var item in v.EnumerateArray())
                if (item.ValueKind == JsonValueKind.String) list.Add(item.GetString()!);
            return list;
        }

        var typeStr = Str("DonorType") ?? "Sperm";
        var donorType = Enum.TryParse<DonorType>(typeStr, ignoreCase: true, out var dt) ? dt : DonorType.Sperm;

        return new Donor
        {
            Id = id,
            ExternalId = Int("ExternalId"),
            Name = Str("Name") ?? string.Empty,
            DonorType = donorType,
            Gender = Str("Gender"),
            Age = Int("Age"),
            AgeGroup = Str("AgeGroup"),
            Height = Int("Height"),
            HeightGroup = Str("HeightGroup"),
            Blood = Str("Blood"),
            Eyes = Str("Eyes"),
            Hair = Str("Hair"),
            Passport = Str("Passport"),
            Location = Str("Location"),
            MoreInformation = Str("MoreInformation"),
            Analysis = Str("Analysis"),
            AMH = Str("AMH"),
            Eggs = Str("Eggs"),
            Tags = StrArr("Tags"),
            Price = Str("Price"),
            Source = Str("Source"),
            Contacts = Str("Contacts"),
            Notes = Str("Notes"),
            OwnerNotes = Str("OwnerNotes"),
            VideoUrl = Str("VideoUrl"),
            PhotoIds = StrArr("PhotoIds"),
            CreatedAt = created,
            UpdatedAt = Str("UpdatedAt") is { } u && DateTime.TryParse(u, out var ud) ? ud.ToUniversalTime() : created,
        };
    }

    public static IReadOnlyDictionary<string, object?> ToAirtableFields(Donor d)
    {
        var dict = new Dictionary<string, object?>
        {
            ["Name"] = d.Name,
            ["DonorType"] = d.DonorType.ToString(),
        };
        void Put(string key, object? value)
        {
            if (value is not null) dict[key] = value;
        }
        Put("ExternalId", d.ExternalId);
        Put("Gender", d.Gender);
        Put("Age", d.Age);
        Put("AgeGroup", d.AgeGroup);
        Put("Height", d.Height);
        Put("HeightGroup", d.HeightGroup);
        Put("Blood", d.Blood);
        Put("Eyes", d.Eyes);
        Put("Hair", d.Hair);
        Put("Passport", d.Passport);
        Put("Location", d.Location);
        Put("MoreInformation", d.MoreInformation);
        Put("Analysis", d.Analysis);
        Put("AMH", d.AMH);
        Put("Eggs", d.Eggs);
        Put("Price", d.Price);
        Put("Source", d.Source);
        Put("Contacts", d.Contacts);
        Put("Notes", d.Notes);
        Put("OwnerNotes", d.OwnerNotes);
        Put("VideoUrl", d.VideoUrl);
        if (d.Tags.Count > 0) dict["Tags"] = d.Tags.ToArray();
        if (d.PhotoIds.Count > 0) dict["PhotoIds"] = d.PhotoIds.ToArray();
        return dict;
    }
}
