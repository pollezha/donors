namespace Donors.Shared.Storage.Airtable;

public sealed class AirtableOptions
{
    public string ApiKey { get; init; } = string.Empty;
    public string BaseId { get; init; } = string.Empty;
    public string DonorsTable { get; init; } = "Donors";
    public string PhotosTable { get; init; } = "Photos";
    /// <summary>Field ID on Photos table holding the attachment (needed for content.airtable.com upload).</summary>
    public string PhotoFieldId { get; init; } = string.Empty;
    public string DataBaseUrl { get; init; } = "https://api.airtable.com/v0";
    public string ContentBaseUrl { get; init; } = "https://content.airtable.com/v0";
}
