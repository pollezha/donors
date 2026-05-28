using Donors.Auth.Options;
using Donors.Shared.Auth;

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

var app = builder.Build();
app.MapControllers();
app.Run();

public partial class Program { }
