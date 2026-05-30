using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Donors.Shared.Storage.Airtable;

public sealed class AirtableHttpClient
{
    private readonly HttpClient _http;
    private readonly AirtableOptions _opt;

    public AirtableHttpClient(HttpClient http, IOptions<AirtableOptions> opt)
    {
        _http = http;
        _opt = opt.Value;
        if (_http.DefaultRequestHeaders.Authorization is null)
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _opt.ApiKey);
    }

    public async Task<JsonDocument> GetRecordAsync(string table, string recordId,
        CancellationToken ct = default)
    {
        var url = $"{_opt.DataBaseUrl}/{_opt.BaseId}/{table}/{recordId}";
        using var resp = await _http.GetAsync(url, ct);
        resp.EnsureSuccessStatusCode();
        var s = await resp.Content.ReadAsStringAsync(ct);
        return JsonDocument.Parse(s);
    }
}
