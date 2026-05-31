using Donors.Shared.Storage.Abstractions;
using Donors.Shared.Storage.Models;

namespace Donors.Dictionaries.Tests;

public sealed class InMemoryDictionaryRepository : IDictionaryRepository
{
    private static readonly IReadOnlyList<DictionaryEntry> _entries = new[]
    {
        new DictionaryEntry { Key = "eyes", Value = "Blue",   Code = null, SortOrder = 0 },
        new DictionaryEntry { Key = "eyes", Value = "Brown",  Code = null, SortOrder = 1 },
        new DictionaryEntry { Key = "hair", Value = "Black",  Code = null, SortOrder = 0 },
        new DictionaryEntry { Key = "hair", Value = "Blonde", Code = null, SortOrder = 1 },
        new DictionaryEntry { Key = "blood", Value = "A(1)+", Code = null, SortOrder = 0 },
        new DictionaryEntry { Key = "blood", Value = "B(3)+", Code = null, SortOrder = 1 },
        new DictionaryEntry { Key = "country", Value = "Russia",  Code = "RU", SortOrder = 0 },
        new DictionaryEntry { Key = "country", Value = "Ukraine", Code = "UA", SortOrder = 1 },
    };

    public Task<IReadOnlyList<DictionaryEntry>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult(_entries);
}
