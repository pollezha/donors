using Donors.Shared.Storage.Abstractions;
using Donors.Shared.Storage.Filters;
using Donors.Shared.Storage.Models;
using Microsoft.Extensions.Options;

namespace Donors.Shared.Storage.Airtable;

public sealed class AirtableDonorRepository : IDonorRepository
{
    private readonly AirtableHttpClient _http;
    private readonly AirtableOptions _opt;

    public AirtableDonorRepository(AirtableHttpClient http, IOptions<AirtableOptions> opt)
    {
        _http = http;
        _opt = opt.Value;
    }

    public async Task<Donor?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        try
        {
            using var doc = await _http.GetRecordAsync(_opt.DonorsTable, id, ct);
            return DonorMapper.FromAirtable(doc.RootElement);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public Task<Page<Donor>> ListAsync(DonorFilter filter, DonorSort sort, PageRequest page, CancellationToken ct = default)
        => throw new NotImplementedException();
    public Task<Donor> CreateAsync(Donor donor, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<Donor?> UpdateAsync(string id, Donor donor, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<bool> DeleteAsync(string id, CancellationToken ct = default) => throw new NotImplementedException();
}
