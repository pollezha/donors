namespace Donors.Shared.Storage.Filters;

public sealed record Page<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int Total);
public sealed record PageRequest(int Page = 1, int PageSize = 24)
{
    public int Offset => (Math.Max(Page, 1) - 1) * PageSize;
}
