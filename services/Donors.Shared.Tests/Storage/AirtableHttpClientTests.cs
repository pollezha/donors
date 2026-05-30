using System.Net;
using Donors.Shared.Storage.Airtable;
using Donors.Shared.Tests.Testing;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Donors.Shared.Tests.Storage;

public class AirtableHttpClientTests
{
    private static AirtableOptions Opts() => new()
    {
        ApiKey = "pat-xxx", BaseId = "appXXX",
        DonorsTable = "Donors", PhotosTable = "Photos", PhotoFieldId = "fldP",
        DataBaseUrl = "https://api.example/v0", ContentBaseUrl = "https://content.example/v0",
    };

    [Fact]
    public async Task GetRecordAsync_sends_GET_with_bearer_to_baseUrl()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, "{\"id\":\"rec1\"}");
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));

        var json = await client.GetRecordAsync("Donors", "rec1");

        json.RootElement.GetProperty("id").GetString().Should().Be("rec1");
        var req = handler.Requests.Single();
        req.Method.Should().Be(HttpMethod.Get);
        req.RequestUri!.ToString().Should().Be("https://api.example/v0/appXXX/Donors/rec1");
        req.Headers.Authorization!.ToString().Should().Be("Bearer pat-xxx");
    }
}
