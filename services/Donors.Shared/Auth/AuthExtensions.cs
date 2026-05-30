using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Donors.Shared.Auth;

public static class AuthExtensions
{
    /// <summary>
    /// Registers JwtOptions, the shared JWT/password services, and the JwtBearer
    /// authentication scheme using the same TokenValidationParameters factory the
    /// Auth service uses — so tokens issued by Donors.Auth validate identically here.
    /// </summary>
    public static IServiceCollection AddSharedJwtBearer(this IServiceCollection services, IConfiguration cfg)
    {
        services.Configure<JwtOptions>(cfg.GetSection("Jwt"));
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        // Configure<TDep> resolves IOptions<JwtOptions> from the final DI container,
        // so test-injected in-memory config (WebApplicationFactory) is honored.
        services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearerOpts, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                var keyBytes = Encoding.UTF8.GetBytes(jwt.SigningKey);
                // Empty key (e.g. plain WebApplicationFactory with default appsettings):
                // skip bearer config so any token yields 401. Startup validation in each
                // service enforces a non-empty key outside Development.
                if (keyBytes.Length == 0) return;
                var key = new SymmetricSecurityKey(keyBytes);
                bearerOpts.TokenValidationParameters = JwtTokenService.BuildValidationParameters(jwt, key);
            });
        services.AddAuthorization();
        return services;
    }

    /// <summary>Adds a permissive dev CORS policy for the configured origins (Cors:Origins).</summary>
    public static IServiceCollection AddDevCors(this IServiceCollection services, IConfiguration cfg, string name = "dev")
    {
        var origins = cfg.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>();
        services.AddCors(o => o.AddPolicy(name, p => p
            .WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));
        return services;
    }
}
