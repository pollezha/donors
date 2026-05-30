using Donors.Auth.Options;
using Donors.Shared.Auth;
using Microsoft.Extensions.Options;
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

builder.Services.Configure<AdminCredentialsOptions>(builder.Configuration.GetSection("Admin"));

builder.Services.AddSharedJwtBearer(builder.Configuration);
builder.Services.AddDevCors(builder.Configuration);

var app = builder.Build();

{
    var jwtOpts = app.Services.GetRequiredService<IOptions<JwtOptions>>().Value;
    var keyByteCount = Encoding.UTF8.GetByteCount(jwtOpts.SigningKey);
    if (keyByteCount == 0 && !app.Environment.IsDevelopment())
        throw new InvalidOperationException(
            "Jwt:SigningKey must be configured outside Development.");
    if (keyByteCount > 0 && keyByteCount < 32)
        throw new InvalidOperationException(
            $"Jwt:SigningKey must be at least 32 bytes for HS256 (got {keyByteCount}).");
}

app.UseCors("dev");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
