using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Testcontainers.MsSql;

namespace CharliesDen.IntegrationTests;

/// <summary>
/// Boots the whole API in memory, pointed at a fresh SQL Server container.
/// xUnit creates ONE of these for every test in the "api" collection, so the
/// container starts once (about 10-20 seconds) rather than once per test.
/// </summary>
public sealed class CharliesDenApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    public static JsonSerializerOptions Json { get; } = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public async Task InitializeAsync() => await _sqlServer.StartAsync();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            // Use a dedicated database instead of 'master' so EnsureCreated builds a clean schema.
            var connectionString = new SqlConnectionStringBuilder(_sqlServer.GetConnectionString())
            {
                InitialCatalog = "CharliesDenTests",
            }.ConnectionString;

            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:CharliesDen"] = connectionString,
                ["Database:InitializeOnStartup"] = "true",
            });
        });
    }

    // WebApplicationFactory already has a DisposeAsync returning ValueTask, so xUnit's
    // Task-returning version is implemented explicitly.
    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _sqlServer.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<CharliesDenApiFactory>
{
    public const string Name = "api";
}
