using System.Text.Json.Serialization;
using CharliesDen.Api.Infrastructure;
using CharliesDen.Application;
using CharliesDen.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ---- Services (dependency injection container) ----------------------------

builder.Services
    .AddApplication()
    .AddInfrastructure();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Send enums as "TissueCultureCup" rather than 1, so the React app reads cleanly.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// RFC 9457 "problem details": every error response has the same JSON shape.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Built-in OpenAPI document at /openapi/v1.json (no Swashbuckle needed since .NET 9).
builder.Services.AddOpenApi();

var app = builder.Build();

// ---- HTTP pipeline (middleware runs top to bottom on each request) ---------

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.MapHealthChecks("/health");

if (app.Configuration.GetValue<bool>("Database:InitializeOnStartup"))
{
    await app.Services.InitializeDatabaseAsync();
}

await app.RunAsync();

// Makes the auto-generated Program class visible to WebApplicationFactory<Program>
// in the integration tests.
public partial class Program;
