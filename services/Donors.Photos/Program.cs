using Donors.Shared.Auth;
using Donors.Shared.Storage.Airtable;
using Donors.Storage.Postgres;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddSharedJwtBearer(builder.Configuration);
builder.Services.AddDevCors(builder.Configuration);

var storageProvider = builder.Configuration["Storage:Provider"] ?? "Postgres";
var usePostgres = string.Equals(storageProvider, "Postgres", StringComparison.OrdinalIgnoreCase);
if (usePostgres)
    builder.Services.AddPostgresPhotoStorage(builder.Configuration);
else
    builder.Services.AddAirtableStorage(builder.Configuration);

var app = builder.Build();

if (usePostgres)
    app.Services.MigrateDonorsDb();   // creates donors + photos tables on first run

app.UseCors("dev");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
