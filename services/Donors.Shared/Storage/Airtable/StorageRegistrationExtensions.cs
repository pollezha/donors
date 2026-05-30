using Donors.Shared.Storage.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Donors.Shared.Storage.Airtable;

public static class StorageRegistrationExtensions
{
    public static IServiceCollection AddAirtableStorage(
        this IServiceCollection services, IConfiguration cfg)
    {
        services.Configure<AirtableOptions>(cfg.GetSection("Airtable"));
        services.AddHttpClient<AirtableHttpClient>();
        services.AddHttpClient("airtable-content");
        services.AddSingleton<IDonorRepository, AirtableDonorRepository>();
        services.AddSingleton<IPhotoRepository>(sp =>
        {
            var api = sp.GetRequiredService<AirtableHttpClient>();
            var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<AirtableOptions>>();
            var factory = sp.GetRequiredService<IHttpClientFactory>();
            return new AirtablePhotoRepository(api, opts, factory.CreateClient("airtable-content"));
        });
        return services;
    }
}
