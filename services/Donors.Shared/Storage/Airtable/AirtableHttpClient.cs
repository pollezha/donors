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

    public async Task<JsonDocument> ListRecordsAsync(string table,
        string? filterByFormula = null,
        int pageSize = 100,
        string? offset = null,
        (string Field, string Direction)? sort = null,
        CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (filterByFormula is not null)
            qs.Add($"filterByFormula={Uri.EscapeDataString(filterByFormula)}");
        qs.Add($"pageSize={pageSize}");
        if (offset is not null) qs.Add($"offset={Uri.EscapeDataString(offset)}");
        if (sort is { } s)
        {
            qs.Add($"sort%5B0%5D%5Bfield%5D={Uri.EscapeDataString(s.Field)}");
            qs.Add($"sort%5B0%5D%5Bdirection%5D={Uri.EscapeDataString(s.Direction)}");
        }
        var url = $"{_opt.DataBaseUrl}/{_opt.BaseId}/{table}?{string.Join('&', qs)}";
        using var resp = await _http.GetAsync(url, ct);
        resp.EnsureSuccessStatusCode();
        return JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
    }

    public async Task<JsonDocument> CreateRecordAsync(string table,
        IReadOnlyDictionary<string, object?> fields, CancellationToken ct = default)
    {
        var url = $"{_opt.DataBaseUrl}/{_opt.BaseId}/{table}";
        var body = JsonSerializer.Serialize(new { fields });
        using var content = new StringContent(body, Encoding.UTF8, "application/json");
        using var resp = await _http.PostAsync(url, content, ct);
        resp.EnsureSuccessStatusCode();
        return JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
    }

    public async Task<JsonDocument> UpdateRecordAsync(string table, string recordId,
        IReadOnlyDictionary<string, object?> fields, CancellationToken ct = default)
    {
        var url = $"{_opt.DataBaseUrl}/{_opt.BaseId}/{table}/{recordId}";
        var body = JsonSerializer.Serialize(new { fields });
        using var req = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
        return JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
    }

    public async Task<bool> DeleteRecordAsync(string table, string recordId,
        CancellationToken ct = default)
    {
        var url = $"{_opt.DataBaseUrl}/{_opt.BaseId}/{table}/{recordId}";
        using var resp = await _http.DeleteAsync(url, ct);
        if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return false;
        resp.EnsureSuccessStatusCode();
        return true;
    }
}
