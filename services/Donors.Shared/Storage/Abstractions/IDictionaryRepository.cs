using Donors.Shared.Storage.Models;

namespace Donors.Shared.Storage.Abstractions;

public interface IDictionaryRepository
{
    Task<IReadOnlyList<DictionaryEntry>> GetAllAsync(CancellationToken ct = default);
}
