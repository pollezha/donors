using Donors.Shared.Storage.Models;

namespace Donors.Storage.Postgres;

/// <summary>Maps the EF <see cref="PhotoRow"/> to the domain <see cref="Photo"/>. The domain
/// Url is the content-proxy path (`/api/photos/{id}/content`) — uniform for Local and future
/// S3 backends, and the only access path the frontend needs. There is no reverse mapping:
/// the repository builds the row (with BlobKey) directly in UploadAsync.</summary>
public static class PostgresPhotoMapper
{
    public static Photo ToDomain(PhotoRow r) => new()
    {
        Id = r.Id,
        DonorId = r.DonorId,
        Category = r.Category,
        OrderIndex = r.OrderIndex,
        Url = $"/api/photos/{r.Id}/content",
        ContentType = r.ContentType,
        CreatedAt = r.CreatedAt,
    };
}
