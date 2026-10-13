using CharliesDen.Application.Common;
using CharliesDen.Domain.Catalog;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace CharliesDen.Application.Catalog;

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<PlantSummaryDto>> SearchPlantsAsync(PlantQuery query, CancellationToken cancellationToken = default);

    /// <returns>The plant, or <c>null</c> if no active plant has that slug.</returns>
    Task<PlantDetailDto?> GetPlantBySlugAsync(string slug, CancellationToken cancellationToken = default);

    Task<PlantDetailDto> CreatePlantAsync(CreatePlantRequest request, CancellationToken cancellationToken = default);

    // Exercise 2: Task<PlantDetailDto?> UpdatePlantAsync(Guid id, UpdatePlantRequest request, CancellationToken cancellationToken = default);
    // Exercise 3: Task<bool> DeactivatePlantAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Use cases for the plant catalog. Controllers stay thin and call into here;
/// this class owns the querying, validation and mapping.
/// </summary>
public sealed class CatalogService(
    ICharliesDenDbContext db,
    IValidator<PlantQuery> queryValidator,
    IValidator<CreatePlantRequest> createValidator) : ICatalogService
{
    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryDto(
                c.Id,
                c.Name,
                c.Slug,
                c.Description,
                c.Plants.Count(p => p.IsActive)))
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<PlantSummaryDto>> SearchPlantsAsync(
        PlantQuery query,
        CancellationToken cancellationToken = default)
    {
        await queryValidator.ValidateAndThrowAsync(query, cancellationToken);

        // Build the query up step by step. Nothing hits the database until
        // CountAsync / ToListAsync, and EF Core turns the whole chain into one SQL statement.
        var plants = ApplyFilters(db.Plants.AsNoTracking().Where(p => p.IsActive), query);

        var totalCount = await plants.CountAsync(cancellationToken);

        var items = await ApplySort(plants, query.Sort)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => new PlantSummaryDto(
                p.Id,
                p.Sku,
                p.Slug,
                p.CommonName,
                p.ScientificName,
                p.Category.Slug,
                p.Category.Name,
                p.Price,
                p.StockQuantity > 0,
                p.Format,
                p.CareLevel,
                p.Light,
                // Runs in memory after the SQL query: EF Core allows client-side
                // code in the final projection.
                p.Environments.ToFlagList(),
                p.IsRare,
                p.ImageUrl))
            .ToListAsync(cancellationToken);

        return new PagedResult<PlantSummaryDto>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<PlantDetailDto?> GetPlantBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var plant = await db.Plants
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive, cancellationToken);

        return plant is null ? null : ToDetailDto(plant);
    }

    public async Task<PlantDetailDto> CreatePlantAsync(
        CreatePlantRequest request,
        CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var category = await db.Categories
            .FirstOrDefaultAsync(c => c.Slug == request.CategorySlug, cancellationToken)
            ?? throw new ValidationException(
                [new ValidationFailure(nameof(request.CategorySlug), $"Category '{request.CategorySlug}' does not exist.")]);

        var sku = request.Sku.Trim().ToUpperInvariant();
        if (await db.Plants.AnyAsync(p => p.Sku == sku, cancellationToken))
        {
            throw new ConflictException($"A plant with SKU '{sku}' already exists.");
        }

        var plant = Plant.Create(
            sku,
            request.CommonName,
            request.ScientificName,
            request.Description,
            category,
            request.Price,
            request.StockQuantity,
            request.Format,
            request.CareLevel,
            request.Light,
            request.Environments.Combine(),
            request.IsRare,
            request.ImageUrl);

        db.Plants.Add(plant);
        await db.SaveChangesAsync(cancellationToken);

        return ToDetailDto(plant);
    }

    internal static IQueryable<Plant> ApplyFilters(IQueryable<Plant> plants, PlantQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            plants = plants.Where(p =>
                p.CommonName.Contains(term) ||
                (p.ScientificName != null && p.ScientificName.Contains(term)) ||
                p.Sku.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            plants = plants.Where(p => p.Category.Slug == query.Category);
        }

        if (query.Environment is { } environment and not PlantEnvironment.None)
        {
            // Bitwise AND on the flags column: SQL Server evaluates ([Environments] & @env) = @env.
            plants = plants.Where(p => (p.Environments & environment) == environment);
        }

        if (query.CareLevel is { } careLevel)
        {
            plants = plants.Where(p => p.CareLevel == careLevel);
        }

        if (query.Format is { } format)
        {
            plants = plants.Where(p => p.Format == format);
        }

        if (query.Light is { } light)
        {
            plants = plants.Where(p => p.Light == light);
        }

        if (query.MinPrice is { } minPrice)
        {
            plants = plants.Where(p => p.Price >= minPrice);
        }

        if (query.MaxPrice is { } maxPrice)
        {
            plants = plants.Where(p => p.Price <= maxPrice);
        }

        if (query.InStockOnly)
        {
            plants = plants.Where(p => p.StockQuantity > 0);
        }

        if (query.RareOnly)
        {
            plants = plants.Where(p => p.IsRare);
        }

        return plants;
    }

    internal static IQueryable<Plant> ApplySort(IQueryable<Plant> plants, PlantSort sort)
    {
        // Every branch ends with a unique key (Id) so paging is stable:
        // without it, rows with equal prices could jump between pages.
        return sort switch
        {
            PlantSort.Name => plants.OrderBy(p => p.CommonName).ThenBy(p => p.Id),
            PlantSort.PriceLowToHigh => plants.OrderBy(p => p.Price).ThenBy(p => p.Id),
            PlantSort.PriceHighToLow => plants.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            PlantSort.Newest => plants.OrderByDescending(p => p.CreatedAtUtc).ThenBy(p => p.Id),
            _ => plants.OrderByDescending(p => p.IsRare).ThenBy(p => p.CommonName).ThenBy(p => p.Id),
        };
    }

    private static PlantDetailDto ToDetailDto(Plant plant) => new(
        plant.Id,
        plant.Sku,
        plant.Slug,
        plant.CommonName,
        plant.ScientificName,
        plant.Description,
        plant.Category.Slug,
        plant.Category.Name,
        plant.Price,
        plant.StockQuantity,
        plant.InStock,
        plant.Format,
        plant.CareLevel,
        plant.Light,
        plant.Environments.ToFlagList(),
        plant.IsRare,
        plant.ImageUrl,
        plant.CreatedAtUtc,
        plant.UpdatedAtUtc,
        Convert.ToBase64String(plant.RowVersion));
}
