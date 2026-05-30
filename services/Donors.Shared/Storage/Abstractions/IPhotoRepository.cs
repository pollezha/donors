using Donors.Shared.Storage.Models;

namespace Donors.Shared.Storage.Abstractions;

public interface IPhotoRepository
{
    Task<IReadOnlyList<Photo>> GetByDonorAsync(string donorId, CancellationToken ct = default);
    Task<Photo?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<Photo> UploadAsync(string donorId, PhotoCategory category, int orderIndex,
        Stream content, string fileName, string contentType, CancellationToken ct = default);
    Task<Stream?> OpenContentAsync(string id, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}
