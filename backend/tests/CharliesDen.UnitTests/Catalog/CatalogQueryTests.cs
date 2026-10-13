using CharliesDen.Application.Catalog;
using CharliesDen.Application.Common;
using CharliesDen.Domain.Catalog;

namespace CharliesDen.UnitTests.Catalog;

/// <summary>
/// ApplyFilters/ApplySort build IQueryable expressions. Running them over an
/// in-memory list (LINQ to Objects) checks the logic without a database.
/// The integration tests check that SQL Server translates them the same way.
/// </summary>
public class CatalogQueryTests
{
    private static readonly List<Plant> Plants =
    [
        TestData.Plant("AQ-1", "Monte Carlo", price: 9.99m, careLevel: CareLevel.Easy,
            environments: PlantEnvironment.Aquarium | PlantEnvironment.Paludarium),
        TestData.Plant("AQ-2", "Dwarf Baby Tears", price: 10.99m, careLevel: CareLevel.Advanced, light: LightLevel.High),
        TestData.Plant("AQ-3", "Bucephalandra", price: 14.99m, stock: 0, isRare: true, careLevel: CareLevel.Moderate,
            environments: PlantEnvironment.Aquarium | PlantEnvironment.Paludarium),
        TestData.Plant("TR-1", "Fittonia", category: TestData.Terrarium, price: 6.99m, format: PlantFormat.Potted,
            environments: PlantEnvironment.Terrarium | PlantEnvironment.Vivarium),
    ];

    private static List<string> Skus(PlantQuery query) =>
        CatalogService.ApplyFilters(Plants.AsQueryable(), query).Select(p => p.Sku).ToList();

    [Fact]
    public void NoFilters_ReturnsEverything()
    {
        Assert.Equal(4, Skus(new PlantQuery()).Count);
    }

    [Fact]
    public void Search_MatchesCommonNameOrSku()
    {
        Assert.Equal(new[] { "AQ-1" }, Skus(new PlantQuery { Search = "Monte" }));
        Assert.Equal(new[] { "TR-1" }, Skus(new PlantQuery { Search = "TR-" }));
    }

    [Fact]
    public void Category_FiltersBySlug()
    {
        Assert.Equal(new[] { "TR-1" }, Skus(new PlantQuery { Category = "terrarium-plants" }));
    }

    [Fact]
    public void Environment_MatchesPlantsThatHaveTheFlag()
    {
        Assert.Equal(new[] { "AQ-1", "AQ-3" }, Skus(new PlantQuery { Environment = PlantEnvironment.Paludarium }));
    }

    [Fact]
    public void PriceRange_IsInclusive()
    {
        Assert.Equal(new[] { "AQ-1", "AQ-2" }, Skus(new PlantQuery { MinPrice = 9.99m, MaxPrice = 10.99m }));
    }

    [Fact]
    public void InStockOnly_HidesSoldOutPlants()
    {
        Assert.DoesNotContain("AQ-3", Skus(new PlantQuery { InStockOnly = true }));
    }

    [Fact]
    public void Filters_Combine()
    {
        var query = new PlantQuery { Environment = PlantEnvironment.Aquarium, CareLevel = CareLevel.Easy };

        Assert.Equal(new[] { "AQ-1" }, Skus(query));
    }

    [Theory]
    [InlineData(PlantSort.PriceLowToHigh, new[] { "TR-1", "AQ-1", "AQ-2", "AQ-3" })]
    [InlineData(PlantSort.PriceHighToLow, new[] { "AQ-3", "AQ-2", "AQ-1", "TR-1" })]
    [InlineData(PlantSort.Name, new[] { "AQ-3", "AQ-2", "TR-1", "AQ-1" })]
    public void ApplySort_OrdersResults(PlantSort sort, string[] expected)
    {
        var sorted = CatalogService.ApplySort(Plants.AsQueryable(), sort).Select(p => p.Sku);

        Assert.Equal(expected, sorted);
    }

    [Fact]
    public void FeaturedSort_PutsRarePlantsFirst()
    {
        var first = CatalogService.ApplySort(Plants.AsQueryable(), PlantSort.Featured).First();

        Assert.True(first.IsRare);
    }

    [Fact]
    public void EnvironmentFlags_RoundTripBetweenListAndFlags()
    {
        var flags = PlantEnvironment.Aquarium | PlantEnvironment.Vivarium;

        Assert.Equal(new[] { PlantEnvironment.Aquarium, PlantEnvironment.Vivarium }, flags.ToFlagList());
        Assert.Equal(flags, flags.ToFlagList().Combine());
    }

    [Theory]
    [InlineData(0, 12, 0, false)]
    [InlineData(25, 12, 3, true)]
    [InlineData(24, 12, 2, true)]
    public void PagedResult_ComputesPages(int total, int pageSize, int expectedPages, bool hasNext)
    {
        var page = new PagedResult<string>([], Page: 1, pageSize, total);

        Assert.Equal(expectedPages, page.TotalPages);
        Assert.Equal(hasNext, page.HasNextPage);
        Assert.False(page.HasPreviousPage);
    }
}
