using Donors.Auth.Options;
using Donors.Shared.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    // Remove StringOutputFormatter so string values are always JSON-serialized
    var stringFormatter = options.OutputFormatters
        .OfType<Microsoft.AspNetCore.Mvc.Formatters.StringOutputFormatter>()
        .FirstOrDefault();
    if (stringFormatter != null)
        options.OutputFormatters.Remove(stringFormatter);
});

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<AdminCredentialsOptions>(builder.Configuration.GetSection("Admin"));
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

// Configure<TDep> variant resolves IOptions<JwtOptions> from the final DI container,
// so test-injected in-memory config (via WebApplicationFactory) is picked up correctly.
builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearerOpts, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;
        var keyBytes = Encoding.UTF8.GetBytes(jwt.SigningKey);
        // Guard against empty key (e.g. plain WebApplicationFactory with default appsettings).
        // SymmetricSecurityKey requires at least 128 bits; with no key token validation will simply
        // fail (401) for any bearer token, which is the correct behaviour when no key is configured.
        if (keyBytes.Length == 0)
        {
            if (!builder.Environment.IsDevelopment())
                throw new InvalidOperationException(
                    "Jwt:SigningKey must be configured outside Development.");
            return;
        }
        bearerOpts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = ClaimTypes.NameIdentifier,
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(o => o.AddPolicy("dev", p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>())
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();
app.UseCors("dev");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
