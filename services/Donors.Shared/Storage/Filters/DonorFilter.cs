using Donors.Shared.Storage.Models;

namespace Donors.Shared.Storage.Filters;

public sealed record DonorFilter
{
    public string? Search { get; init; }
    public DonorType? DonorType { get; init; }
    public IReadOnlyList<string>? AgeGroups { get; init; }
    public IReadOnlyList<string>? HeightGroups { get; init; }
    public IReadOnlyList<string>? Blood { get; init; }
    public IReadOnlyList<string>? Eyes { get; init; }
    public IReadOnlyList<string>? Hair { get; init; }
    public IReadOnlyList<string>? Passport { get; init; }
    public IReadOnlyList<string>? Location { get; init; }
    public IReadOnlyList<string>? Tags { get; init; }
}
