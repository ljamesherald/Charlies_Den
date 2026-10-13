using CharliesDen.Domain.Catalog;

namespace CharliesDen.UnitTests;

/// <summary>Small builders so each test only states the details it cares about.</summary>
internal static class TestData
{
    public static Category Aquatic { get; } = Category.Create("Aquatic Plants", "Underwater plants.", 1);
    public static Category Terrarium { get; } = Category.Create("Terrarium Plants", "Humid enclosures.", 2);

    public static Plant Plant(
        string sku = "AQ-100",
        string name = "Test Plant",
        Category? category = null,
        decimal price = 10m,
        int stock = 5,
        PlantFormat format = PlantFormat.TissueCultureCup,
        CareLevel careLevel = CareLevel.Easy,
        LightLevel light = LightLevel.Low,
        PlantEnvironment environments = PlantEnvironment.Aquarium,
        bool isRare = false) =>
        global::CharliesDen.Domain.Catalog.Plant.Create(
            sku,
            name,
            scientificName: null,
            description: "A plant used in tests.",
            category ?? Aquatic,
            price,
            stock,
            format,
            careLevel,
            light,
            environments,
            isRare);
}
