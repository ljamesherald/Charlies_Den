using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CharliesDen.Application.Catalog;

namespace CharliesDen.IntegrationTests;

/// <summary>
/// Tests for the study exercises in docs/STUDY_GUIDE.md.
/// They are skipped until you build the feature: delete the Skip argument,
/// run the tests, watch them fail, then implement until they pass (red, green, refactor).
/// </summary>
[Collection(ApiCollection.Name)]
public class ExerciseTests(CharliesDenApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private static JsonSerializerOptions Json => CharliesDenApiFactory.Json;

    // ---- Exercise 2: update with optimistic concurrency ----------------------

    [Fact(Skip = "Exercise 2: implement PUT /api/plants/{id}")]
    public async Task UpdatePlant_ChangesPriceAndStock()
    {
        var created = await CreatePlantAsync();

        var response = await _client.PutAsJsonAsync($"/api/plants/{created.Id}", new
        {
            commonName = created.CommonName,
            description = created.Description,
            price = 12.50m,
            stockQuantity = 3,
            concurrencyToken = created.ConcurrencyToken,
        }, Json);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<PlantDetailDto>(Json);
        Assert.Equal(12.50m, updated!.Price);
        Assert.Equal(3, updated.StockQuantity);
        Assert.NotNull(updated.UpdatedAtUtc);
        Assert.NotEqual(created.ConcurrencyToken, updated.ConcurrencyToken);
    }

    [Fact(Skip = "Exercise 2: return 409 when the concurrency token is stale")]
    public async Task UpdatePlant_WithStaleToken_Returns409()
    {
        var created = await CreatePlantAsync();
        var update = new
        {
            commonName = created.CommonName,
            description = created.Description,
            price = 11m,
            stockQuantity = 1,
            concurrencyToken = created.ConcurrencyToken,
        };

        var first = await _client.PutAsJsonAsync($"/api/plants/{created.Id}", update, Json);
        var second = await _client.PutAsJsonAsync($"/api/plants/{created.Id}", update, Json); // same, now-stale token

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact(Skip = "Exercise 2: return 404 for an unknown id")]
    public async Task UpdatePlant_UnknownId_Returns404()
    {
        var response = await _client.PutAsJsonAsync($"/api/plants/{Guid.NewGuid()}", new
        {
            commonName = "Ghost",
            description = "Does not exist.",
            price = 1m,
            stockQuantity = 0,
            concurrencyToken = "AAAAAAAAB9E=",
        }, Json);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---- Exercise 3: soft delete ---------------------------------------------

    [Fact(Skip = "Exercise 3: implement DELETE /api/plants/{id} as a soft delete")]
    public async Task DeletePlant_HidesItFromTheCatalog()
    {
        var created = await CreatePlantAsync();

        var delete = await _client.DeleteAsync($"/api/plants/{created.Id}");
        var fetch = await _client.GetAsync($"/api/plants/{created.Slug}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, fetch.StatusCode);
    }

    private async Task<PlantDetailDto> CreatePlantAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/plants", CatalogApiTests.NewPlantRequest(), Json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PlantDetailDto>(Json))!;
    }
}
