using CharliesDen.Domain.Catalog;
using CharliesDen.Domain.Common;

namespace CharliesDen.UnitTests.Domain;

public class PlantTests
{
    [Fact]
    public void Create_NormalizesSkuAndBuildsSlug()
    {
        var plant = TestData.Plant(sku: " aq-042 ", name: "Monte Carlo");

        Assert.Equal("AQ-042", plant.Sku);
        Assert.Equal("monte-carlo-aq-042", plant.Slug);
        Assert.True(plant.IsActive);
        Assert.NotEqual(Guid.Empty, plant.Id);
    }

    [Fact]
    public void Create_RoundsPriceToCents()
    {
        var plant = TestData.Plant(price: 9.999m);

        Assert.Equal(10.00m, plant.Price);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Create_RejectsNonPositivePrice(decimal price)
    {
        var error = Assert.Throws<DomainException>(() => TestData.Plant(price: price));
        Assert.Contains("Price", error.Message);
    }

    [Fact]
    public void Create_RejectsPlantWithNoEnvironment()
    {
        Assert.Throws<DomainException>(() => TestData.Plant(environments: PlantEnvironment.None));
    }

    [Fact]
    public void AdjustStock_AddsAndRemovesUnits()
    {
        var plant = TestData.Plant(stock: 5);

        plant.AdjustStock(+10);
        plant.AdjustStock(-3);

        Assert.Equal(12, plant.StockQuantity);
        Assert.True(plant.InStock);
    }

    [Fact]
    public void AdjustStock_CannotGoBelowZero()
    {
        var plant = TestData.Plant(stock: 2);

        Assert.Throws<DomainException>(() => plant.AdjustStock(-3));
        Assert.Equal(2, plant.StockQuantity); // unchanged after a failed operation
    }

    [Fact]
    public void SuitsEnvironment_ChecksIndividualFlags()
    {
        var plant = TestData.Plant(environments: PlantEnvironment.Aquarium | PlantEnvironment.Paludarium);

        Assert.True(plant.SuitsEnvironment(PlantEnvironment.Aquarium));
        Assert.True(plant.SuitsEnvironment(PlantEnvironment.Paludarium));
        Assert.False(plant.SuitsEnvironment(PlantEnvironment.Terrarium));
        Assert.False(plant.SuitsEnvironment(PlantEnvironment.None));
    }
}
