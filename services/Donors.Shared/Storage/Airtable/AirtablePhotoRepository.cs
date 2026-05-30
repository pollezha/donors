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

    public Task<Photo?> GetByIdAsync(string id, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Photo> UploadAsync(string donorId, PhotoCategory category, int orderIndex, Stream content, string fileName, string contentType, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Stream?> OpenContentAsync(string id, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<bool> DeleteAsync(string id, CancellationToken ct = default) => throw new NotImplementedException();
}
