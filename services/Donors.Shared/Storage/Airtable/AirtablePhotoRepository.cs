using Donors.Shared.Storage.Abstractions;
using Donors.Shared.Storage.Models;
using Microsoft.Extensions.Options;

namespace Donors.Shared.Storage.Airtable;

public sealed class AirtablePhotoRepository : IPhotoRepository
{
    private readonly AirtableHttpClient _api;
    private readonly AirtableOptions _opt;
    private readonly HttpClient _content;

    public AirtablePhotoRepository(
        AirtableHttpClient api,
        IOptions<AirtableOptions> opt,
        HttpClient contentClient)
    {
        _api = api;
        _opt = opt.Value;
        _content = contentClient;
    }

    public async Task<IReadOnlyList<Photo>> GetByDonorAsync(string donorId, CancellationToken ct = default)
    {
        var formula = $"FIND('{donorId.Replace("'", @"\'")}',ARRAYJOIN({{DonorId}}))";
        using var doc = await _api.ListRecordsAsync(_opt.PhotosTable, filterByFormula: formula, pageSize: 100, ct: ct);
        var list = new List<Photo>();
        foreach (var r in doc.RootElement.GetProperty("records").EnumerateArray())
            list.Add(PhotoMapper.FromAirtable(r));
        return list.OrderBy(p => p.OrderIndex).ToArray();
    }

    public async Task<Photo?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        try
        {
            using var doc = await _api.GetRecordAsync(_opt.PhotosTable, id, ct);
            return PhotoMapper.FromAirtable(doc.RootElement);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }
    public async Task<Photo> UploadAsync(string donorId, PhotoCategory category, int orderIndex,
        Stream content, string fileName, string contentType, CancellationToken ct = default)
    {
        // 1) Create metadata record
        var fields = new Dictionary<string, object?>
        {
            ["DonorId"] = new[] { donorId },
            ["Category"] = category.ToString(),
            ["OrderIndex"] = orderIndex,
        };
        string newId;
        using (var doc = await _api.CreateRecordAsync(_opt.PhotosTable, fields, ct))
            newId = doc.RootElement.GetProperty("id").GetString()!;

        // 2) Upload attachment to content API
        using var ms = new MemoryStream();
        await content.CopyToAsync(ms, ct);
        var base64 = Convert.ToBase64String(ms.ToArray());

        var body = System.Text.Json.JsonSerializer.Serialize(new
        {
            contentType,
            filename = fileName,
            file = base64,
        });
        var uploadUrl = $"{_opt.ContentBaseUrl}/{_opt.BaseId}/{newId}/{_opt.PhotoFieldId}/uploadAttachment";
        using var req = new HttpRequestMessage(HttpMethod.Post, uploadUrl)
        {
            Content = new System.Net.Http.StringContent(body, System.Text.Encoding.UTF8, "application/json"),
        };
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _opt.ApiKey);
        using var resp = await _content.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
        var respJson = await resp.Content.ReadAsStringAsync(ct);
        using var afterDoc = System.Text.Json.JsonDocument.Parse(respJson);
        return PhotoMapper.FromAirtable(afterDoc.RootElement);
    }
    public async Task<Stream?> OpenContentAsync(string id, CancellationToken ct = default)
    {
        var photo = await GetByIdAsync(id, ct);
        if (photo?.Url is null) return null;
        var resp = await _content.GetAsync(photo.Url, HttpCompletionOption.ResponseHeadersRead, ct);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadAsStreamAsync(ct);
    }

    public Task<bool> DeleteAsync(string id, CancellationToken ct = default)
        => _api.DeleteRecordAsync(_opt.PhotosTable, id, ct);
}
