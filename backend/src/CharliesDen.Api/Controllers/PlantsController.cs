using CharliesDen.Application.Catalog;
using CharliesDen.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace CharliesDen.Api.Controllers;

/// <summary>
/// Thin controller: translate HTTP into a service call and the result back into HTTP.
/// Validation errors and conflicts are thrown by the service and turned into
/// problem-details responses by GlobalExceptionHandler.
/// </summary>
[ApiController]
[Route("api/plants")]
[Produces("application/json")]
public sealed class PlantsController(ICatalogService catalog) : ControllerBase
{
    /// <summary>Search and filter the catalog. Example: GET /api/plants?environment=Aquarium&amp;careLevel=Easy&amp;sort=PriceLowToHigh</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<PlantSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<PlantSummaryDto>>> Search(
        [FromQuery] PlantQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await catalog.SearchPlantsAsync(query, cancellationToken));
    }

    [HttpGet("{slug}")]
    [ProducesResponseType<PlantDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlantDetailDto>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var plant = await catalog.GetPlantBySlugAsync(slug, cancellationToken);
        return plant is null ? NotFound() : Ok(plant);
    }

    /// <summary>
    /// Add a plant to the catalog.
    /// Open to anyone for now; Exercise 6 locks it down to the Admin role.
    /// </summary>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType<PlantDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PlantDetailDto>> Create(
        CreatePlantRequest request,
        CancellationToken cancellationToken)
    {
        var plant = await catalog.CreatePlantAsync(request, cancellationToken);

        // 201 Created + a Location header pointing at GET /api/plants/{slug}.
        return CreatedAtAction(nameof(GetBySlug), new { slug = plant.Slug }, plant);
    }

    // Exercise 2: [HttpPut("{id:guid}")]    Update(...)  -> 200, 404, 409 on stale ConcurrencyToken
    // Exercise 3: [HttpDelete("{id:guid}")] Delete(...)  -> 204, 404 (soft delete)
}
