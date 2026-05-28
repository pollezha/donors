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
var app = builder.Build();
app.MapControllers();
app.Run();

public partial class Program { }
