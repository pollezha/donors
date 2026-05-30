using System.Net;
using Donors.Shared.Storage.Airtable;
using Donors.Shared.Storage.Filters;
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

    [Fact]
    public async Task ListAsync_builds_formula_and_returns_mapped_page()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, """
            {"records":[
              {"id":"r1","createdTime":"2026-05-28T00:00:00.000Z","fields":{"Name":"A","DonorType":"Sperm"}},
              {"id":"r2","createdTime":"2026-05-28T00:00:00.000Z","fields":{"Name":"B","DonorType":"Sperm"}}
            ]}
        """);
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtableDonorRepository(client, Options.Create(Opts()));

        var page = await repo.ListAsync(
            new DonorFilter
            {
                Search = "ni",
                DonorType = Donors.Shared.Storage.Models.DonorType.Sperm,
                Eyes = new[] { "Green", "Blue" },
            },
            DonorSort.Default,
            new PageRequest(1, 2));

        page.Items.Should().HaveCount(2);
        page.PageNumber.Should().Be(1);
        page.PageSize.Should().Be(2);
        var url = handler.Requests.Single().RequestUri!.ToString();
        var decoded = Uri.UnescapeDataString(url);
        decoded.Should().Contain("AND(");
        decoded.Should().Contain("SEARCH(LOWER('ni'),LOWER({Name}&''))");
        decoded.Should().Contain("{DonorType}='Sperm'");
        decoded.Should().Contain("OR({Eyes}='Green',{Eyes}='Blue')");
    }

    [Fact]
    public async Task CreateAsync_posts_fields_and_returns_donor_with_id()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, """
            {"id":"recNew","createdTime":"2026-05-28T00:00:00.000Z",
             "fields":{"Name":"New","DonorType":"Egg"}}
        """);
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtableDonorRepository(client, Options.Create(Opts()));

        var created = await repo.CreateAsync(new Donors.Shared.Storage.Models.Donor
        {
            Name = "New",
            DonorType = Donors.Shared.Storage.Models.DonorType.Egg,
        });

        created.Id.Should().Be("recNew");
        handler.RequestBodies.Single().Should().Contain("\"Name\":\"New\"");
        handler.RequestBodies.Single().Should().Contain("\"DonorType\":\"Egg\"");
    }

    [Fact]
    public async Task UpdateAsync_patches_fields_and_returns_updated()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, """
            {"id":"rec1","createdTime":"2026-05-28T00:00:00.000Z",
             "fields":{"Name":"Renamed","DonorType":"Sperm"}}
        """);
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtableDonorRepository(client, Options.Create(Opts()));

        var updated = await repo.UpdateAsync("rec1", new Donors.Shared.Storage.Models.Donor
        {
            Name = "Renamed",
            DonorType = Donors.Shared.Storage.Models.DonorType.Sperm,
        });

        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Renamed");
    }

    [Fact]
    public async Task UpdateAsync_returns_null_on_404()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.NotFound, "{}");
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtableDonorRepository(client, Options.Create(Opts()));

        (await repo.UpdateAsync("recX", new Donors.Shared.Storage.Models.Donor { Name = "X", DonorType = Donors.Shared.Storage.Models.DonorType.Sperm })).Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_returns_true_on_success()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, "{\"deleted\":true,\"id\":\"rec1\"}");
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtableDonorRepository(client, Options.Create(Opts()));

        (await repo.DeleteAsync("rec1")).Should().BeTrue();
    }

    [Fact]
    public async Task ListAsync_escapes_quotes_and_backslashes_in_filter_values()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, "{\"records\":[]}");
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtableDonorRepository(client, Options.Create(Opts()));

        await repo.ListAsync(
            new Donors.Shared.Storage.Filters.DonorFilter { Search = @"O'Bri\an" },
            DonorSort.Default,
            new PageRequest(1, 10));

        var decoded = Uri.UnescapeDataString(handler.Requests.Single().RequestUri!.ToString());
        // Input O'Bri\an -> escape '\' first (\ -> \\) => O'Bri\\an
        // -> then escape ' (' -> \') => O\'Bri\\an. So the quote gets ONE backslash,
        // and the original backslash becomes TWO inside LOWER('...').
        decoded.Should().Contain(@"SEARCH(LOWER('O\'Bri\\an'),LOWER({Name}&''))");
    }
}
