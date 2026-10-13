using CharliesDen.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using static CharliesDen.Domain.Catalog.PlantEnvironment;

namespace CharliesDen.Infrastructure.Persistence.Seed;

/// <summary>
/// Starter catalog so the shop has something to show on first run.
/// Wired up through EF Core's UseSeeding / UseAsyncSeeding (EF Core 9+), which run
/// automatically after EnsureCreated() or Migrate().
/// </summary>
internal static class CatalogSeedData
{
    public static void Seed(DbContext context)
    {
        if (context.Set<Category>().Any())
        {
            return;
        }

        context.AddRange(BuildPlants());
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        if (await context.Set<Category>().AnyAsync(cancellationToken))
        {
            return;
        }

        context.AddRange(BuildPlants());
        await context.SaveChangesAsync(cancellationToken);
    }

    private static List<Plant> BuildPlants()
    {
        var aquatic = Category.Create(
            "Aquatic Plants",
            "Stem plants, rosettes, epiphytes and carpets for planted aquariums.",
            sortOrder: 1);
        var mosses = Category.Create(
            "Mosses & Liverworts",
            "Soft textures for hardscape, background walls and shrimp tanks.",
            sortOrder: 2);
        var terrarium = Category.Create(
            "Terrarium Plants",
            "Compact, humidity-loving foliage for closed terrariums and vivariums.",
            sortOrder: 3);
        var orchids = Category.Create(
            "Miniature Orchids",
            "Rare species orchids that stay small enough for a glass enclosure.",
            sortOrder: 4);
        var carnivorous = Category.Create(
            "Carnivorous Plants",
            "Sundews, butterworts and bladderworts that trap their own food.",
            sortOrder: 5);

        return
        [
            // Aquatic
            Plant.Create("AQ-001", "Monte Carlo", "Micranthemum tweediei",
                "A bright green carpeting plant that tolerates more temperature swings than most carpets. Spreads quickly under medium light with CO2.",
                aquatic, 9.99m, 40, PlantFormat.TissueCultureCup, CareLevel.Easy, LightLevel.Medium, Aquarium | Paludarium),
            Plant.Create("AQ-002", "Dwarf Baby Tears 'Cuba'", "Hemianthus callitrichoides",
                "One of the smallest aquarium plants in the hobby. Forms a dense, lawn-like carpet with high light, CO2 and a fine substrate.",
                aquatic, 10.99m, 25, PlantFormat.TissueCultureCup, CareLevel.Advanced, LightLevel.High, Aquarium),
            Plant.Create("AQ-003", "Anubias nana 'Petite'", "Anubias barteri var. nana 'Petite'",
                "Tiny, nearly indestructible rhizome plant. Tie it to rock or wood; never bury the rhizome.",
                aquatic, 12.99m, 30, PlantFormat.TissueCultureCup, CareLevel.Easy, LightLevel.Low, Aquarium | Paludarium | Vivarium),
            Plant.Create("AQ-004", "Bucephalandra 'Brownie Blue'", "Bucephalandra sp.",
                "A slow-growing Bornean rheophyte with a blue-green sheen on its leaves. Collectors prize it for nano and shrimp tanks.",
                aquatic, 14.99m, 8, PlantFormat.TissueCultureCup, CareLevel.Moderate, LightLevel.Low, Aquarium | Paludarium, isRare: true),
            Plant.Create("AQ-005", "Java Fern 'Windelov'", "Microsorum pteropus 'Windelov'",
                "The classic lace-tipped fern. Hardy, low-light and ignored by most herbivorous fish.",
                aquatic, 11.49m, 20, PlantFormat.Potted, CareLevel.Easy, LightLevel.Low, Aquarium | Paludarium),
            Plant.Create("AQ-006", "Cryptocoryne wendtii 'Green'", "Cryptocoryne wendtii",
                "A dependable midground rosette that does well in low light and root-tab-fed substrate. May 'melt' after planting, then recovers.",
                aquatic, 8.99m, 35, PlantFormat.TissueCultureCup, CareLevel.Easy, LightLevel.Low, Aquarium),
            Plant.Create("AQ-007", "Rotala 'H'ra'", "Rotala sp. 'H'ra'",
                "A fine-leaved stem plant that turns deep orange-red under high light with lean nitrate.",
                aquatic, 9.49m, 0, PlantFormat.TissueCultureCup, CareLevel.Moderate, LightLevel.High, Aquarium),
            Plant.Create("AQ-008", "Dwarf Hairgrass 'Mini'", "Eleocharis acicularis 'Mini'",
                "Grass-like blades that form a short meadow. Trim to keep it tight and bushy.",
                aquatic, 9.99m, 18, PlantFormat.TissueCultureCup, CareLevel.Moderate, LightLevel.Medium, Aquarium | Paludarium),
            Plant.Create("AQ-009", "Pogostemon 'Downoi'", "Pogostemon helferi",
                "A star-shaped foreground plant with crinkled leaves, native to Thailand.",
                aquatic, 10.49m, 12, PlantFormat.TissueCultureCup, CareLevel.Moderate, LightLevel.Medium, Aquarium),

            // Mosses & liverworts
            Plant.Create("MS-001", "Christmas Moss", "Vesicularia montagnei",
                "Grows in neat triangular fronds that look like little fir trees. Great on driftwood and moss walls.",
                mosses, 7.99m, 50, PlantFormat.Portion, CareLevel.Easy, LightLevel.Low, Aquarium | Paludarium | Vivarium),
            Plant.Create("MS-002", "Mini Pellia", "Riccardia chamedryfolia",
                "A dense, dark-green liverwort that clings to hardscape without much help. Shrimp love grazing it.",
                mosses, 12.99m, 6, PlantFormat.Portion, CareLevel.Moderate, LightLevel.Low, Aquarium | Paludarium, isRare: true),
            Plant.Create("MS-003", "Mood Moss", "Dicranum scoparium",
                "Cushiony terrestrial moss for terrarium landscapes. Mist lightly; avoid standing water.",
                mosses, 8.49m, 22, PlantFormat.Portion, CareLevel.Easy, LightLevel.Medium, Terrarium | Vivarium),

            // Terrarium
            Plant.Create("TR-001", "Fittonia 'Mini White'", "Fittonia albivenis",
                "Nerve plant with white veining on dark leaves. A terrarium staple that wilts dramatically when dry and recovers just as fast.",
                terrarium, 6.99m, 40, PlantFormat.Potted, CareLevel.Easy, LightLevel.Low, Terrarium | Vivarium),
            Plant.Create("TR-002", "String of Turtles", "Peperomia prostrata",
                "Trailing stems of round, patterned leaves that look like tiny turtle shells.",
                terrarium, 9.99m, 15, PlantFormat.Potted, CareLevel.Moderate, LightLevel.Medium, Terrarium | Vivarium),
            Plant.Create("TR-003", "Oak Leaf Creeping Fig", "Ficus pumila 'Quercifolia'",
                "A miniature climbing fig that covers backgrounds with tiny lobed leaves.",
                terrarium, 7.49m, 28, PlantFormat.Potted, CareLevel.Easy, LightLevel.Medium, Terrarium | Vivarium | Paludarium),
            Plant.Create("TR-004", "Ruby Red Spikemoss", "Selaginella erythropus",
                "A fern ally with red stems and lacy green fronds. Needs constant humidity.",
                terrarium, 8.99m, 10, PlantFormat.Potted, CareLevel.Moderate, LightLevel.Low, Terrarium | Vivarium),
            Plant.Create("TR-005", "Marcgravia 'Rubra'", "Marcgravia sp.",
                "A shingling vine that presses flat leaves against cork or glass, maturing from green to burgundy.",
                terrarium, 24.99m, 4, PlantFormat.TissueCultureCup, CareLevel.Moderate, LightLevel.Medium, Vivarium | Terrarium, isRare: true),

            // Orchids
            Plant.Create("OR-001", "Dendrobium cuthbertsonii", "Dendrobium cuthbertsonii",
                "A New Guinea highland orchid whose flowers can last for months. Wants cool nights and constant moisture.",
                orchids, 34.99m, 3, PlantFormat.TissueCultureCup, CareLevel.Advanced, LightLevel.Medium, Terrarium | Vivarium, isRare: true),
            Plant.Create("OR-002", "Masdevallia decumana", "Masdevallia decumana",
                "Large, spotted triangular flowers on a compact plant. Cool-growing and humidity-dependent.",
                orchids, 39.99m, 2, PlantFormat.Potted, CareLevel.Advanced, LightLevel.Low, Terrarium | Vivarium, isRare: true),
            Plant.Create("OR-003", "Lepanthes telipogoniflora", "Lepanthes telipogoniflora",
                "Among the tiniest orchids in cultivation. Its flowers are smaller than a fingernail.",
                orchids, 44.99m, 0, PlantFormat.TissueCultureCup, CareLevel.Advanced, LightLevel.Low, Vivarium, isRare: true),
            Plant.Create("OR-004", "Restrepia guttulata", "Restrepia guttulata",
                "Striped, insect-like flowers that bloom repeatedly from the same leaves. A forgiving first miniature orchid.",
                orchids, 19.99m, 7, PlantFormat.Potted, CareLevel.Moderate, LightLevel.Low, Terrarium | Vivarium),

            // Carnivorous
            Plant.Create("CV-001", "Cape Sundew", "Drosera capensis",
                "Sticky tentacled leaves that curl around prey. Easy, fast-growing and a great first carnivore.",
                carnivorous, 8.99m, 30, PlantFormat.TissueCultureCup, CareLevel.Easy, LightLevel.High, Terrarium),
            Plant.Create("CV-002", "Grass-leaf Bladderwort", "Utricularia graminifolia",
                "Grows submersed as a carpet or emersed in a terrarium, trapping microscopic prey in tiny bladders.",
                carnivorous, 13.99m, 9, PlantFormat.TissueCultureCup, CareLevel.Moderate, LightLevel.Medium, Aquarium | Paludarium | Terrarium),
            Plant.Create("CV-003", "Butterwort 'Tina'", "Pinguicula 'Tina'",
                "A Mexican butterwort hybrid with succulent rosettes and pink flowers. Catches fungus gnats on greasy leaves.",
                carnivorous, 11.99m, 14, PlantFormat.TissueCultureCup, CareLevel.Easy, LightLevel.High, Terrarium),
        ];
    }
}
