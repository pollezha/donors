using System.Net.Http.Headers;
using Donors.Shared.Auth;
using Donors.Shared.Storage.Abstractions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Donors.Cards.Tests;

public sealed class CardsTestFixture : WebApplicationFactory<Program>
{
    public InMemoryDonorRepository Repo { get; } = new();

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Program.cs reads Storage:Provider via builder.Configuration during startup, before
        // WebApplicationFactory's ConfigureAppConfiguration overrides are layered in. Setting it at
        // host-configuration level too ensures the test host stays on the inert Airtable path.
        builder.ConfigureHostConfiguration(cfg => cfg.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Storage:Provider"] = "Airtable",
        }));
        builder.ConfigureAppConfiguration((_, cfg) => cfg.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Storage:Provider"] = "Airtable",
            ["Jwt:SigningKey"] = "test-signing-key-at-least-32-bytes-long!!",
            ["Jwt:Issuer"] = "donors-auth",
            ["Jwt:Audience"] = "donors",
            ["Jwt:LifetimeDays"] = "7",
            ["Airtable:ApiKey"] = "x", ["Airtable:BaseId"] = "x",
            ["Airtable:PhotoFieldId"] = "x",
        }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDonorRepository>();
            services.AddSingleton<IDonorRepository>(Repo);
        });
        return base.CreateHost(builder);
    }

    public HttpClient CreateAuthorizedClient()
    {
        var c = CreateClient();
        var jwt = Services.GetRequiredService<IJwtTokenService>();
        var token = jwt.Issue("admin", DateTime.UtcNow).Token;
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return c;
    }
}
