using System.Text.Json;
using Donors.Shared.Storage.Airtable;
using Donors.Shared.Storage.Models;
using FluentAssertions;
using Xunit;

namespace Donors.Shared.Tests.Storage;

public class PhotoMapperTests
{
    [Fact]
    public void FromAirtable_reads_first_attachment_url()
    {
        var json = """
        {
          "id":"recP1","createdTime":"2026-05-28T00:00:00.000Z",
          "fields":{
            "DonorId":["recDonor1"],"Category":"Main","OrderIndex":0,
            "Url":[{"id":"att1","url":"https://v5.airtableusercontent.com/x.jpg","type":"image/jpeg"}]
          }
        }
        """;
        using var doc = JsonDocument.Parse(json);

        var p = PhotoMapper.FromAirtable(doc.RootElement);

        p.Id.Should().Be("recP1");
        p.DonorId.Should().Be("recDonor1");
        p.Category.Should().Be(PhotoCategory.Main);
        p.OrderIndex.Should().Be(0);
        p.Url.Should().Be("https://v5.airtableusercontent.com/x.jpg");
        p.ContentType.Should().Be("image/jpeg");
    }
}
