using CharliesDen.Domain.Catalog;

namespace CharliesDen.Application.Catalog;

// DTOs (Data Transfer Objects) are the shapes the API sends and receives.
// They are deliberately separate from the entities so the database schema can
// change without breaking the React app, and so we never over-post or leak fields.

public sealed record CategoryDto(Guid Id, string Name, string Slug, string Description, int PlantCount);

/// <summary>The compact shape shown on catalog cards.</summary>
public sealed record PlantSummaryDto(
    Guid Id,
    string Sku,
    string Slug,
    string CommonName,
    string? ScientificName,
    string CategorySlug,
    string CategoryName,
    decimal Price,
    bool InStock,
    PlantFormat Format,
    CareLevel CareLevel,
    LightLevel Light,
    IReadOnlyList<PlantEnvironment> Environments,
    bool IsRare,
    string? ImageUrl);

/// <summary>Everything the plant detail page needs.</summary>
public sealed record PlantDetailDto(
    Guid Id,
    string Sku,
    string Slug,
    string CommonName,
    string? ScientificName,
    string Description,
    string CategorySlug,
    string CategoryName,
    decimal Price,
    int StockQuantity,
    bool InStock,
    PlantFormat Format,
    CareLevel CareLevel,
    LightLevel Light,
    IReadOnlyList<PlantEnvironment> Environments,
    bool IsRare,
    string? ImageUrl,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    string ConcurrencyToken);

/// <summary>Body of POST /api/plants.</summary>
public sealed record CreatePlantRequest
{
    public string Sku { get; init; } = string.Empty;
    public string CommonName { get; init; } = string.Empty;
    public string? ScientificName { get; init; }
    public string Description { get; init; } = string.Empty;
    public string CategorySlug { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public PlantFormat Format { get; init; }
    public CareLevel CareLevel { get; init; }
    public LightLevel Light { get; init; }
    public IReadOnlyList<PlantEnvironment> Environments { get; init; } = [];
    public bool IsRare { get; init; }
    public string? ImageUrl { get; init; }
}

public enum PlantSort
{
    /// <summary>Rare plants first, then alphabetical.</summary>
    Featured = 0,
    Name = 1,
    PriceLowToHigh = 2,
    PriceHighToLow = 3,
    Newest = 4,
}

/// <summary>Query-string filters for GET /api/plants. Every filter is optional.</summary>
public sealed record PlantQuery
{
    public const int DefaultPageSize = 12;
    public const int MaxPageSize = 48;

    public string? Search { get; init; }
    public string? Category { get; init; }
    public PlantEnvironment? Environment { get; init; }
    public CareLevel? CareLevel { get; init; }
    public PlantFormat? Format { get; init; }
    public LightLevel? Light { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool InStockOnly { get; init; }
    public bool RareOnly { get; init; }
    public PlantSort Sort { get; init; } = PlantSort.Featured;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = DefaultPageSize;
}
