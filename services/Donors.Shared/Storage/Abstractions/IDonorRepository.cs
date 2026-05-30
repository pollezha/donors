using Donors.Shared.Storage.Filters;
using Donors.Shared.Storage.Models;

namespace Donors.Shared.Storage.Abstractions;

public interface IDonorRepository
{
    Task<Donor?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<Page<Donor>> ListAsync(DonorFilter filter, DonorSort sort, PageRequest page, CancellationToken ct = default);
    Task<Donor> CreateAsync(Donor donor, CancellationToken ct = default);
    Task<Donor?> UpdateAsync(string id, Donor donor, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}
