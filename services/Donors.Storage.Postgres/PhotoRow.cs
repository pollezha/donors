using Donors.Shared.Storage.Models;

namespace Donors.Storage.Postgres;

/// <summary>EF entity for the `photos` table. Holds metadata only; the binary lives in the
/// blob store, addressed by <see cref="BlobKey"/>.</summary>
public sealed class PhotoRow
{
    public string Id { get; set; } = string.Empty;
    public string DonorId { get; set; } = string.Empty;
    public PhotoCategory Category { get; set; }
    public int OrderIndex { get; set; }
    public string? ContentType { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string BlobKey { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
