using System.Net;
using Donors.Shared.Storage.Airtable;
using Donors.Shared.Tests.Testing;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Donors.Shared.Tests.Storage;

public class AirtableDonorRepositoryTests
{
    private static AirtableOptions Opts() => new()
    {
        ApiKey = "k", BaseId = "app", DonorsTable = "Donors", PhotosTable = "Photos",
        PhotoFieldId = "fldP", DataBaseUrl = "https://api.example/v0",
        ContentBaseUrl = "https://content.example/v0",
    };

    [Fact]
    public async Task GetByIdAsync_returns_mapped_donor()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, """
            {"id":"rec1","createdTime":"2026-05-28T00:00:00.000Z",
             "fields":{"Name":"X","DonorType":"Sperm","Age":24}}
        """);
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtableDonorRepository(client, Options.Create(Opts()));

        var donor = await repo.GetByIdAsync("rec1");

        donor.Should().NotBeNull();
        donor!.Name.Should().Be("X");
        donor.Age.Should().Be(24);
    }

    [Fact]
    public async Task GetByIdAsync_returns_null_on_404()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.NotFound, "{}");
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtableDonorRepository(client, Options.Create(Opts()));

        (await repo.GetByIdAsync("recX")).Should().BeNull();
    }
}
