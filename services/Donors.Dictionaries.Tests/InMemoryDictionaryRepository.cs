using Donors.Shared;
using Donors.Shared.Storage.Abstractions;
using Donors.Shared.Storage.Models;

namespace Donors.Dictionaries.Tests;

public sealed class InMemoryDictionaryRepository : IDictionaryRepository
{
    private static readonly IReadOnlyList<DictionaryEntry> _entries = new[]
    {
        new DictionaryEntry { Id = DeterministicGuid.Create("eyes|blue"),    Key = "eyes",    Value = "Blue",   Code = "blue",    SortOrder = 1 },
        new DictionaryEntry { Id = DeterministicGuid.Create("eyes|brown"),   Key = "eyes",    Value = "Brown",  Code = "brown",   SortOrder = 2 },
        new DictionaryEntry { Id = DeterministicGuid.Create("hair|black"),   Key = "hair",    Value = "Black",  Code = "black",   SortOrder = 0 },
        new DictionaryEntry { Id = DeterministicGuid.Create("hair|blonde"),  Key = "hair",    Value = "Blonde", Code = "blonde",  SortOrder = 1 },
        new DictionaryEntry { Id = DeterministicGuid.Create("blood|a1-plus"), Key = "blood",  Value = "A(1)+",  Code = "a1-plus", SortOrder = 0 },
        new DictionaryEntry { Id = DeterministicGuid.Create("blood|b3-plus"), Key = "blood",  Value = "B(3)+",  Code = "b3-plus", SortOrder = 2 },
        new DictionaryEntry { Id = DeterministicGuid.Create("country|ru"),   Key = "country", Value = "Russia",  Code = "RU", SortOrder = 138 },
        new DictionaryEntry { Id = DeterministicGuid.Create("country|ua"),   Key = "country", Value = "Ukraine", Code = "UA", SortOrder = 178 },
    };

    public Task<IReadOnlyList<DictionaryEntry>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult(_entries);
}
