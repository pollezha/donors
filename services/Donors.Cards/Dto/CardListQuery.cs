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
}
