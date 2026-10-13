using CharliesDen.Application.Common;
using CharliesDen.Infrastructure.Persistence;
using CharliesDen.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CharliesDen.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "CharliesDen";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<AuditingInterceptor>();

        // The (serviceProvider, options) overload reads the connection string when the
        // DbContext is first created, not at startup. That lets integration tests swap in
        // a throwaway SQL Server container just by overriding configuration.
        services.AddDbContext<CharliesDenDbContext>((serviceProvider, options) =>
        {
            var connectionString = serviceProvider
                .GetRequiredService<IConfiguration>()
                .GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringName}' is not configured.");

            options
                .UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(maxRetryCount: 5))
                .AddInterceptors(serviceProvider.GetRequiredService<AuditingInterceptor>())
                .UseSeeding((context, _) => CatalogSeedData.Seed(context))
                .UseAsyncSeeding((context, _, cancellationToken) => CatalogSeedData.SeedAsync(context, cancellationToken));
        });

        // Services ask for the interface; it resolves to the same scoped DbContext instance.
        services.AddScoped<ICharliesDenDbContext>(sp => sp.GetRequiredService<CharliesDenDbContext>());

        services.AddHealthChecks().AddDbContextCheck<CharliesDenDbContext>("database");

        return services;
    }

    /// <summary>
    /// Creates the database (and seeds it) if it doesn't exist yet.
    ///
    /// EnsureCreated is fine for a first run, but it can't evolve an existing schema.
    /// Exercise 1 in docs/STUDY_GUIDE.md replaces it with EF Core migrations.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CharliesDenDbContext>();

        // EnableRetryOnFailure (configured above) can't retry work inside a transaction it didn't
        // start, and EF Core wraps schema creation + seeding in one. Running it through the
        // execution strategy makes the whole unit retriable. Keep this wrapper when you
        // switch to MigrateAsync in Exercise 1.
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(
            async ct => await db.Database.EnsureCreatedAsync(ct),
            cancellationToken);
    }
}
