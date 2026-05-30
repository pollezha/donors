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

    [Fact]
    public async Task UploadAsync_creates_record_then_uploads_attachment()
    {
        var dataHandler = new FakeHttpHandler()
            .Enqueue(HttpStatusCode.OK, """
              {"id":"recNew","createdTime":"2026-05-28T00:00:00.000Z",
               "fields":{"DonorId":["recD"],"Category":"Main","OrderIndex":0}}
            """);
        var contentHandler = new FakeHttpHandler()
            .Enqueue(HttpStatusCode.OK, """
              {"id":"recNew","createdTime":"2026-05-28T00:00:00.000Z",
               "fields":{"DonorId":["recD"],"Category":"Main","OrderIndex":0,
                         "Url":[{"id":"a","url":"https://content/x.jpg","type":"image/jpeg"}]}}
            """);

        var dataClient = new HttpClient(dataHandler);
        var contentClient = new HttpClient(contentHandler);
        var api = new AirtableHttpClient(dataClient, Options.Create(Opts()));
        var repo = new AirtablePhotoRepository(api, Options.Create(Opts()), contentClient);

        using var fileStream = new MemoryStream(new byte[] { 1, 2, 3, 4 });
        var photo = await repo.UploadAsync("recD",
            Donors.Shared.Storage.Models.PhotoCategory.Main, 0,
            fileStream, "x.jpg", "image/jpeg");

        photo.Id.Should().Be("recNew");
        photo.Url.Should().Be("https://content/x.jpg");

        dataHandler.Requests.Single().Method.Should().Be(HttpMethod.Post);
        dataHandler.RequestBodies.Single().Should().Contain("\"Category\":\"Main\"");

        var uploadReq = contentHandler.Requests.Single();
        uploadReq.Method.Should().Be(HttpMethod.Post);
        uploadReq.RequestUri!.ToString().Should()
            .Be("https://content.example/v0/app/recNew/fldP/uploadAttachment");
        contentHandler.RequestBodies.Single().Should()
            .Contain("\"contentType\":\"image/jpeg\"")
            .And.Contain("\"filename\":\"x.jpg\"")
            .And.Contain("\"file\":\"AQIDBA==\"");
    }

    [Fact]
    public async Task GetByIdAsync_returns_photo()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, """
          {"id":"p1","createdTime":"2026-05-28T00:00:00.000Z",
           "fields":{"DonorId":["recD"],"Category":"Gallery","OrderIndex":2,
                     "Url":[{"id":"a","url":"https://content/y.jpg","type":"image/jpeg"}]}}
        """);
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtablePhotoRepository(client, Options.Create(Opts()), new HttpClient(new FakeHttpHandler()));

        var p = await repo.GetByIdAsync("p1");
        p.Should().NotBeNull();
        p!.Url.Should().Be("https://content/y.jpg");
    }

    [Fact]
    public async Task OpenContentAsync_streams_attachment_bytes()
    {
        var dataHandler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, """
          {"id":"p1","createdTime":"2026-05-28T00:00:00.000Z",
           "fields":{"DonorId":["recD"],"Category":"Main","OrderIndex":0,
                     "Url":[{"id":"a","url":"https://content/x.jpg","type":"image/jpeg"}]}}
        """);
        var contentHandler = new FakeHttpHandler().EnqueueBytes(HttpStatusCode.OK,
            new byte[] { 0xFF, 0xD8, 0xFF }, "image/jpeg");

        var dataClient = new HttpClient(dataHandler);
        var contentClient = new HttpClient(contentHandler);
        var api = new AirtableHttpClient(dataClient, Options.Create(Opts()));
        var repo = new AirtablePhotoRepository(api, Options.Create(Opts()), contentClient);

        using var s = await repo.OpenContentAsync("p1");
        s.Should().NotBeNull();
        using var ms = new MemoryStream();
        await s!.CopyToAsync(ms);
        ms.ToArray().Should().Equal(new byte[] { 0xFF, 0xD8, 0xFF });

        contentHandler.Requests.Single().RequestUri!.ToString().Should().Be("https://content/x.jpg");
    }

    [Fact]
    public async Task DeleteAsync_returns_true()
    {
        var handler = new FakeHttpHandler().Enqueue(HttpStatusCode.OK, "{\"deleted\":true}");
        var http = new HttpClient(handler);
        var client = new AirtableHttpClient(http, Options.Create(Opts()));
        var repo = new AirtablePhotoRepository(client, Options.Create(Opts()), new HttpClient(new FakeHttpHandler()));

        (await repo.DeleteAsync("p1")).Should().BeTrue();
    }
}
