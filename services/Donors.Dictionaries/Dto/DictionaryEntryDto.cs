using Donors.Shared.Storage.Models;

namespace Donors.Dictionaries.Dto;

public sealed record DictionaryEntryDto(Guid Id, string Value, string? Code)
{
    public static DictionaryEntryDto FromDomain(DictionaryEntry e) => new(e.Id, e.Value, e.Code);
}
