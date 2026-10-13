using CharliesDen.Domain.Common;

namespace CharliesDen.Domain.Catalog;

/// <summary>
/// A plant listed in the shop.
///
/// Setters are private: state only changes through methods that enforce the rules
/// (a "rich" domain model, as opposed to an "anemic" bag of public properties).
/// </summary>
public sealed class Plant : AuditableEntity
{
    public const int SkuMaxLength = 32;
    public const int NameMaxLength = 120;
    public const int DescriptionMaxLength = 4000;

    private Plant() { }

    public string Sku { get; private set; } = string.Empty;
    public string CommonName { get; private set; } = string.Empty;
    public string? ScientificName { get; private set; }
    public string Slug { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }

    public PlantFormat Format { get; private set; }
    public CareLevel CareLevel { get; private set; }
    public LightLevel Light { get; private set; }
    public PlantEnvironment Environments { get; private set; }

    /// <summary>Rare cultivars get a badge in the shop and are a good candidate for waitlists later.</summary>
    public bool IsRare { get; private set; }

    /// <summary>Inactive plants are hidden from the shop. See Exercise 3 in docs/STUDY_GUIDE.md.</summary>
    public bool IsActive { get; private set; } = true;

    public string? ImageUrl { get; private set; }

    /// <summary>
    /// SQL Server rowversion, changed by the database on every update.
    /// EF Core uses it for optimistic concurrency. See Exercise 2.
    /// </summary>
    public byte[] RowVersion { get; private set; } = [];

    public bool InStock => StockQuantity > 0;

    public static Plant Create(
        string sku,
        string commonName,
        string? scientificName,
        string description,
        Category category,
        decimal price,
        int stockQuantity,
        PlantFormat format,
        CareLevel careLevel,
        LightLevel light,
        PlantEnvironment environments,
        bool isRare = false,
        string? imageUrl = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentException.ThrowIfNullOrWhiteSpace(commonName);
        ArgumentNullException.ThrowIfNull(category);

        if (price <= 0)
        {
            throw new DomainException("Price must be greater than zero.");
        }

        if (stockQuantity < 0)
        {
            throw new DomainException("Stock quantity cannot be negative.");
        }

        if (environments == PlantEnvironment.None)
        {
            throw new DomainException("A plant must suit at least one environment.");
        }

        return new Plant
        {
            Sku = sku.Trim().ToUpperInvariant(),
            CommonName = commonName.Trim(),
            ScientificName = string.IsNullOrWhiteSpace(scientificName) ? null : scientificName.Trim(),
            Slug = Common.Slug.From($"{commonName} {sku}"),
            Description = description.Trim(),
            Category = category,
            CategoryId = category.Id,
            Price = decimal.Round(price, 2),
            StockQuantity = stockQuantity,
            Format = format,
            CareLevel = careLevel,
            Light = light,
            Environments = environments,
            IsRare = isRare,
            ImageUrl = imageUrl,
        };
    }

    /// <summary>Adds (positive) or removes (negative) stock, e.g. after a lab harvest or a sale.</summary>
    public void AdjustStock(int delta)
    {
        if (StockQuantity + delta < 0)
        {
            throw new DomainException(
                $"Cannot remove {-delta} units of {Sku}; only {StockQuantity} in stock.");
        }

        StockQuantity += delta;
    }

    public bool SuitsEnvironment(PlantEnvironment environment) =>
        environment != PlantEnvironment.None && Environments.HasFlag(environment);
}
