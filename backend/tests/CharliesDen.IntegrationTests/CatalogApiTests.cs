using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CharliesDen.Application.Catalog;
using CharliesDen.Application.Common;
using CharliesDen.Domain.Catalog;

namespace CharliesDen.IntegrationTests;

[Collection(ApiCollection.Name)]
public class CatalogApiTests(CharliesDenApiFactory factory)
{
    private const int SeededPlantCount = 24;
    private readonly HttpClient _client = factory.CreateClient();
    private static JsonSerializerOptions Json => CharliesDenApiFactory.Json;

    [Fact]
    public async Task GetCategories_ReturnsSeededCategoriesInOrder()
    {
        var categories = await _client.GetFromJsonAsync<List<CategoryDto>>("/api/categories", Json);

        Assert.NotNull(categories);
        Assert.Equal(5, categories.Count);
        Assert.Equal("aquatic-plants", categories[0].Slug);
        Assert.All(categories, c => Assert.True(c.PlantCount > 0));
    }

    [Fact]
    public async Task SearchPlants_ReturnsFirstPageWithPagingInfo()
    {
        var page = await _client.GetFromJsonAsync<PagedResult<PlantSummaryDto>>("/api/plants", Json);

        Assert.NotNull(page);
        Assert.Equal(1, page.Page);
        Assert.Equal(PlantQuery.DefaultPageSize, page.Items.Count);
        Assert.True(page.TotalCount >= SeededPlantCount);
        Assert.True(page.Items[0].IsRare, "Featured sort lists rare plants first.");
    }

    [Fact]
    public async Task SearchPlants_FiltersAreTranslatedToSql()
    {
        var page = await _client.GetFromJsonAsync<PagedResult<PlantSummaryDto>>(
            "/api/plants?environment=Aquarium&careLevel=Easy&inStockOnly=true&sort=PriceLowToHigh&pageSize=48",
            Json);

        Assert.NotNull(page);
        Assert.NotEmpty(page.Items);
        Assert.All(page.Items, plant =>
        {
            Assert.Contains(PlantEnvironment.Aquarium, plant.Environments);
            Assert.Equal(CareLevel.Easy, plant.CareLevel);
            Assert.True(plant.InStock);
        });

        var prices = page.Items.Select(p => p.Price).ToList();
        Assert.Equal(prices.Order(), prices);
    }

    [Fact]
    public async Task SearchPlants_InvalidQuery_Returns400ProblemDetails()
    {
        var response = await _client.GetAsync("/api/plants?pageSize=500");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(body.RootElement.GetProperty("errors").TryGetProperty("pageSize", out _));
    }

    [Fact]
    public async Task GetPlantBySlug_ReturnsDetail()
    {
        var plant = await _client.GetFromJsonAsync<PlantDetailDto>("/api/plants/monte-carlo-aq-001", Json);

        Assert.NotNull(plant);
        Assert.Equal("AQ-001", plant.Sku);
        Assert.Equal("Micranthemum tweediei", plant.ScientificName);
        Assert.Equal(PlantFormat.TissueCultureCup, plant.Format);
        Assert.False(string.IsNullOrEmpty(plant.ConcurrencyToken));
    }

    [Fact]
    public async Task GetPlantBySlug_Unknown_Returns404()
    {
        var response = await _client.GetAsync("/api/plants/not-a-real-plant");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreatePlant_Returns201AndCanBeFetched()
    {
        var request = NewPlantRequest();

        var response = await _client.PostAsJsonAsync("/api/plants", request, Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<PlantDetailDto>(Json);
        Assert.NotNull(created);
        Assert.Equal(request.Sku, created.Sku);
        Assert.Equal(new[] { PlantEnvironment.Aquarium, PlantEnvironment.Paludarium }, created.Environments);
        Assert.NotNull(response.Headers.Location);

        var fetched = await _client.GetFromJsonAsync<PlantDetailDto>(response.Headers.Location, Json);
        Assert.Equal(created.Id, fetched!.Id);
    }

    [Fact]
    public async Task CreatePlant_DuplicateSku_Returns409()
    {
        var request = NewPlantRequest() with { Sku = "AQ-001" };

        var response = await _client.PostAsJsonAsync("/api/plants", request, Json);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreatePlant_UnknownCategory_Returns400()
    {
        var request = NewPlantRequest() with { CategorySlug = "cacti" };

        var response = await _client.PostAsJsonAsync("/api/plants", request, Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Health_ReportsHealthyDatabase()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    /// <summary>A unique SKU per call, since every test shares one database.</summary>
    internal static CreatePlantRequest NewPlantRequest() => new()
    {
        Sku = $"T-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
        CommonName = "Staurogyne repens",
        ScientificName = "Staurogyne repens",
        Description = "A compact, bushy foreground stem plant.",
        CategorySlug = "aquatic-plants",
        Price = 9.49m,
        StockQuantity = 24,
        Format = PlantFormat.TissueCultureCup,
        CareLevel = CareLevel.Easy,
        Light = LightLevel.Medium,
        Environments = [PlantEnvironment.Aquarium, PlantEnvironment.Paludarium],
    };
}
