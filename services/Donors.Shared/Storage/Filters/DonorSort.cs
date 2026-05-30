namespace Donors.Shared.Storage.Filters;

public enum DonorSortField { CreatedAt, UpdatedAt, Age, Height, Name }
public enum SortOrder { Asc, Desc }

public sealed record DonorSort(DonorSortField Field, SortOrder Order)
{
    public static DonorSort Default { get; } = new(DonorSortField.UpdatedAt, SortOrder.Desc);
}
