using CharliesDen.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CharliesDen.Infrastructure.Persistence.Configurations;

internal sealed class PlantConfiguration : IEntityTypeConfiguration<Plant>
{
    public void Configure(EntityTypeBuilder<Plant> builder)
    {
        builder.ToTable("Plants");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Sku).IsRequired().HasMaxLength(Plant.SkuMaxLength);
        builder.Property(p => p.CommonName).IsRequired().HasMaxLength(Plant.NameMaxLength);
        builder.Property(p => p.ScientificName).HasMaxLength(Plant.NameMaxLength);
        builder.Property(p => p.Slug).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(Plant.DescriptionMaxLength);
        builder.Property(p => p.ImageUrl).HasMaxLength(500);

        // Money: always set precision explicitly. The SQL Server default for decimal is (18,2)
        // and EF Core logs a warning if you rely on it.
        builder.Property(p => p.Price).HasPrecision(10, 2);

        // Single-value enums are stored as readable strings ("TissueCultureCup")...
        builder.Property(p => p.Format).HasConversion<string>().HasMaxLength(32);
        builder.Property(p => p.CareLevel).HasConversion<string>().HasMaxLength(16);
        builder.Property(p => p.Light).HasConversion<string>().HasMaxLength(16);
        // ...but the [Flags] enum stays an int so SQL can do bitwise filtering on it.
        builder.Property(p => p.Environments);

        // SQL Server 'rowversion': changes automatically on every UPDATE.
        // EF Core adds "WHERE RowVersion = @original" to updates and throws
        // DbUpdateConcurrencyException when someone else changed the row first.
        builder.Property(p => p.RowVersion).IsRowVersion();

        builder.Ignore(p => p.InStock);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Plants)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict); // never cascade-delete a category's plants

        builder.HasIndex(p => p.Sku).IsUnique();
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => new { p.IsActive, p.CategoryId });
    }
}
