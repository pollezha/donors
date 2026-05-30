using Donors.Shared.Storage.Abstractions;
using Donors.Shared.Storage.Filters;
using Donors.Shared.Storage.Models;

namespace Donors.Cards.Tests;

public sealed class InMemoryDonorRepository : IDonorRepository
{
    public readonly Dictionary<string, Donor> Store = new();
    private int _seq = 0;

    public Task<Donor?> GetByIdAsync(string id, CancellationToken ct = default)
        => Task.FromResult(Store.TryGetValue(id, out var d) ? d : null);

    public Task<Page<Donor>> ListAsync(DonorFilter filter, DonorSort sort, PageRequest page, CancellationToken ct = default)
    {
        IEnumerable<Donor> q = Store.Values;
        if (filter.DonorType is { } dt) q = q.Where(d => d.DonorType == dt);
        if (!string.IsNullOrWhiteSpace(filter.Search))
            q = q.Where(d => d.Name.Contains(filter.Search!, StringComparison.OrdinalIgnoreCase));
        var items = q.Skip(page.Offset).Take(page.PageSize).ToArray();
        return Task.FromResult(new Page<Donor>(items, page.Page, page.PageSize, Store.Count));
    }

    public Task<Donor> CreateAsync(Donor donor, CancellationToken ct = default)
    {
        var id = $"recX{++_seq}";
        var saved = donor with { Id = id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        Store[id] = saved;
        return Task.FromResult(saved);
    }

    public Task<Donor?> UpdateAsync(string id, Donor donor, CancellationToken ct = default)
    {
        if (!Store.ContainsKey(id)) return Task.FromResult<Donor?>(null);
        var saved = donor with { Id = id, UpdatedAt = DateTime.UtcNow };
        Store[id] = saved;
        return Task.FromResult<Donor?>(saved);
    }

    public Task<bool> DeleteAsync(string id, CancellationToken ct = default)
        => Task.FromResult(Store.Remove(id));
}
