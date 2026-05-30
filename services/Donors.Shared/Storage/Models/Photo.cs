namespace Donors.Shared.Storage.Models;

public sealed record Photo
{
    public string Id { get; init; } = string.Empty;
    public string DonorId { get; init; } = string.Empty;
    public PhotoCategory Category { get; init; } = PhotoCategory.Main;
    public int OrderIndex { get; init; }
    public string? Url { get; init; }
    public string? ContentType { get; init; }
    public DateTime CreatedAt { get; init; }
}
