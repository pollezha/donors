using System.Text.Json;
using Donors.Shared.Storage.Models;

namespace Donors.Shared.Storage.Airtable;

public static class PhotoMapper
{
    public static Photo FromAirtable(JsonElement record)
    {
        var id = record.GetProperty("id").GetString()!;
        var created = record.GetProperty("createdTime").GetDateTime().ToUniversalTime();
        var f = record.GetProperty("fields");

        string donorId = "";
        if (f.TryGetProperty("DonorId", out var dj) && dj.ValueKind == JsonValueKind.Array
            && dj.GetArrayLength() > 0)
            donorId = dj[0].GetString() ?? "";

        var category = PhotoCategory.Main;
        if (f.TryGetProperty("Category", out var cj) && cj.ValueKind == JsonValueKind.String
            && Enum.TryParse<PhotoCategory>(cj.GetString(), out var pc)) category = pc;

        var order = 0;
        if (f.TryGetProperty("OrderIndex", out var oj) && oj.ValueKind == JsonValueKind.Number)
            order = oj.GetInt32();

        string? url = null, ct = null;
        if (f.TryGetProperty("Url", out var uj) && uj.ValueKind == JsonValueKind.Array
            && uj.GetArrayLength() > 0)
        {
            var first = uj[0];
            url = first.TryGetProperty("url", out var u) ? u.GetString() : null;
            ct = first.TryGetProperty("type", out var t) ? t.GetString() : null;
        }

        return new Photo
        {
            Id = id,
            DonorId = donorId,
            Category = category,
            OrderIndex = order,
            Url = url,
            ContentType = ct,
            CreatedAt = created,
        };
    }
}
