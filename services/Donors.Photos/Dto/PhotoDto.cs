using Donors.Shared.Storage.Models;
namespace Donors.Photos.Dto;
public sealed record PhotoDto(string Id, string DonorId, PhotoCategory Category, int OrderIndex,
    string? Url, string? ContentType, DateTime CreatedAt)
{
    public static PhotoDto FromDomain(Photo p) => new(p.Id, p.DonorId, p.Category, p.OrderIndex, p.Url, p.ContentType, p.CreatedAt);
}
