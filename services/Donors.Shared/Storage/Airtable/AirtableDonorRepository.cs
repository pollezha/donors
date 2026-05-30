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

    public async Task<Page<Donor>> ListAsync(DonorFilter filter, DonorSort sort, PageRequest page, CancellationToken ct = default)
    {
        var formula = BuildFilterFormula(filter);
        using var doc = await _http.ListRecordsAsync(
            _opt.DonorsTable,
            filterByFormula: formula,
            pageSize: page.PageSize,
            offset: null,
            sort: (sort.Field.ToString(), sort.Order == SortOrder.Asc ? "asc" : "desc"),
            ct: ct);

        var items = new List<Donor>();
        foreach (var rec in doc.RootElement.GetProperty("records").EnumerateArray())
            items.Add(DonorMapper.FromAirtable(rec));

        return new Page<Donor>(items, page.Page, page.PageSize, items.Count);
    }

    private static string? BuildFilterFormula(DonorFilter f)
    {
        var clauses = new List<string>();
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var s = f.Search.Replace("'", @"\'");
            clauses.Add($"SEARCH(LOWER('{s}'),LOWER({{Name}}&''))");
        }
        if (f.DonorType is { } dt) clauses.Add($"{{DonorType}}='{dt}'");
        void In(string field, IReadOnlyList<string>? values)
        {
            if (values is null || values.Count == 0) return;
            var ors = values.Select(v => $"{{{field}}}='{v.Replace("'", @"\'")}'");
            clauses.Add($"OR({string.Join(',', ors)})");
        }
        In("AgeGroup", f.AgeGroups);
        In("HeightGroup", f.HeightGroups);
        In("Blood", f.Blood);
        In("Eyes", f.Eyes);
        In("Hair", f.Hair);
        In("Passport", f.Passport);
        In("Location", f.Location);
        In("Tags", f.Tags);

        return clauses.Count switch
        {
            0 => null,
            1 => clauses[0],
            _ => $"AND({string.Join(',', clauses)})",
        };
    }
    public async Task<Donor> CreateAsync(Donor donor, CancellationToken ct = default)
    {
        var fields = DonorMapper.ToAirtableFields(donor);
        using var doc = await _http.CreateRecordAsync(_opt.DonorsTable, fields, ct);
        return DonorMapper.FromAirtable(doc.RootElement);
    }
    public async Task<Donor?> UpdateAsync(string id, Donor donor, CancellationToken ct = default)
    {
        try
        {
            var fields = DonorMapper.ToAirtableFields(donor);
            using var doc = await _http.UpdateRecordAsync(_opt.DonorsTable, id, fields, ct);
            return DonorMapper.FromAirtable(doc.RootElement);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public Task<bool> DeleteAsync(string id, CancellationToken ct = default)
        => _http.DeleteRecordAsync(_opt.DonorsTable, id, ct);
}
