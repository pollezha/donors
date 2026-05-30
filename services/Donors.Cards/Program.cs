using Donors.Shared.Auth;
using Donors.Shared.Storage.Airtable;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter());
});
builder.Services.AddSharedJwtBearer(builder.Configuration);
builder.Services.AddDevCors(builder.Configuration);
builder.Services.AddAirtableStorage(builder.Configuration);

var app = builder.Build();
app.UseCors("dev");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
