using CharliesDen.Application.Common;
using CharliesDen.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CharliesDen.Infrastructure.Persistence;

public sealed class CharliesDenDbContext(DbContextOptions<CharliesDenDbContext> options)
    : DbContext(options), ICharliesDenDbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Plant> Plants => Set<Plant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> in this assembly (see /Configurations),
        // which keeps this method from growing into hundreds of lines.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CharliesDenDbContext).Assembly);
    }
}
