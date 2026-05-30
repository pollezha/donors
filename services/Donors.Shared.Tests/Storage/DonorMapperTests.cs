using System.Text.Json;
using Donors.Shared.Storage.Airtable;
using Donors.Shared.Storage.Models;
using FluentAssertions;
using Xunit;

namespace Donors.Shared.Tests.Storage;

public class DonorMapperTests
{
    [Fact]
    public void FromAirtable_parses_minimal_record()
    {
        var json = """
        {
          "id":"recNIKITA","createdTime":"2026-05-28T10:00:00.000Z",
          "fields":{
            "ExternalId":140,"Name":"NIKITA","DonorType":"Sperm","Gender":"Male",
            "Age":24,"AgeGroup":"18-24","Height":187,"HeightGroup":"180+",
            "Blood":"A(2)+","Eyes":"Green","Hair":"Blonde","Passport":"Russia",
            "Location":"Vietnam","Tags":["athletic","tall"],"PhotoIds":["recPh1","recPh2"]
          }
        }
        """;
        using var doc = JsonDocument.Parse(json);

        var d = DonorMapper.FromAirtable(doc.RootElement);

        d.Id.Should().Be("recNIKITA");
        d.ExternalId.Should().Be(140);
        d.Name.Should().Be("NIKITA");
        d.DonorType.Should().Be(DonorType.Sperm);
        d.Age.Should().Be(24);
        d.Tags.Should().Equal("athletic", "tall");
        d.PhotoIds.Should().Equal("recPh1", "recPh2");
        d.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public void ToAirtableFields_writes_enum_as_string_and_skips_id()
    {
        var d = new Donor
        {
            Id = "recX",
            Name = "Test",
            DonorType = DonorType.Egg,
            Tags = new[] { "a", "b" },
            PhotoIds = new[] { "recPh1" },
        };

        var fields = DonorMapper.ToAirtableFields(d);

        fields.Should().NotContainKey("Id");
        fields["Name"].Should().Be("Test");
        fields["DonorType"].Should().Be("Egg");
        ((string[])fields["Tags"]!).Should().Equal("a", "b");
        ((string[])fields["PhotoIds"]!).Should().Equal("recPh1");
    }

    [Fact]
    public void FromAirtable_handles_missing_optional_fields()
    {
        var json = """
        {
          "id":"recX","createdTime":"2026-05-28T10:00:00.000Z",
          "fields":{ "Name":"Min", "DonorType":"Sperm" }
        }
        """;
        using var doc = JsonDocument.Parse(json);

        var d = DonorMapper.FromAirtable(doc.RootElement);

        d.Age.Should().BeNull();
        d.Eyes.Should().BeNull();
        d.Tags.Should().BeEmpty();
        d.PhotoIds.Should().BeEmpty();
    }
}
