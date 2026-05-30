using Donors.Shared.Storage.Airtable;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Donors.Shared.Tests.Storage;

public class AirtableOptionsTests
{
    [Fact]
    public void Binds_from_configuration()
    {
        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Airtable:ApiKey"] = "pat-xxx",
                ["Airtable:BaseId"] = "appXXX",
                ["Airtable:DonorsTable"] = "Donors",
                ["Airtable:PhotosTable"] = "Photos",
                ["Airtable:PhotoFieldId"] = "fldYYY",
            })
            .Build();

        var opt = cfg.GetSection("Airtable").Get<AirtableOptions>()!;
        opt.ApiKey.Should().Be("pat-xxx");
        opt.BaseId.Should().Be("appXXX");
        opt.DonorsTable.Should().Be("Donors");
        opt.PhotosTable.Should().Be("Photos");
        opt.PhotoFieldId.Should().Be("fldYYY");
    }
}
