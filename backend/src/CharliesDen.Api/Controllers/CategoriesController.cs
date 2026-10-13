using CharliesDen.Application.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace CharliesDen.Api.Controllers;

[ApiController]
[Route("api/categories")]
[Produces("application/json")]
public sealed class CategoriesController(ICatalogService catalog) : ControllerBase
{
    /// <summary>All shop categories with a count of active plants in each.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CategoryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var categories = await catalog.GetCategoriesAsync(cancellationToken);
        return Ok(categories);
    }
}
