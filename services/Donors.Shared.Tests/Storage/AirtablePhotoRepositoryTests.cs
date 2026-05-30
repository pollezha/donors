using System.Net;
using Donors.Shared.Storage.Airtable;
using Donors.Shared.Tests.Testing;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Donors.Shared.Tests.Storage;

public class AirtablePhotoRepositoryTests
{
    private static AirtableOptions Opts() => new()
    {
        ApiKey = "k", BaseId = "app", DonorsTable = "Donors", PhotosTable = "Photos",
        PhotoFieldId = "fldP", DataBaseUrl = "https://api.example/v0",
        ContentBaseUrl = "https://content.example/v0",
    };

    [Fact]
    public async Task GetByDonorAsync_filters_by_donor_id()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, """
          {"records":[
            {"id":"p1","createdTime":"2026-05-28T00:00:00.000Z",
             "fields":{"DonorId":["recD"],"Category":"Main","OrderIndex":0,
                       "Url":[{"id":"a","url":"u","type":"image/jpeg"}]}}
          ]}
        """);
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtablePhotoRepository(client, Options.Create(Opts()),
            new HttpClient(new FakeHttpHandler()));

        var list = await repo.GetByDonorAsync("recD");
        list.Should().HaveCount(1);
        var url = handler.Requests.Single().RequestUri!.ToString();
        Uri.UnescapeDataString(url).Should().Contain("FIND('recD',ARRAYJOIN({DonorId}))");
    }
}
