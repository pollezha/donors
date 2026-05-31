using Donors.Shared.Storage.Models;

namespace Donors.Cards.Dto;

public sealed record CardListQuery
{
    public string? Search { get; init; }
    public DonorType? Type { get; init; }
    public string? SortBy { get; init; }       // "updatedAt"|"createdAt"|"age"|"height"|"name"
    public string? Order { get; init; }        // "asc"|"desc"
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 24;

    // Multi-select filters: comma-separated (e.g. ?eyes=<id1>,<id2>). eyes/hair/blood/
    // passport/location are dictionary-entry uuids; age/height are bucket slugs; tags are
    // free strings. Split into lists in the controller.
    public string? Age { get; init; }
    public string? Height { get; init; }
    public string? Blood { get; init; }
    public string? Eyes { get; init; }
    public string? Hair { get; init; }
    public string? Passport { get; init; }
    public string? Location { get; init; }
    public string? Tags { get; init; }
}
