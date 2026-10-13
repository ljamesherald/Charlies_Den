using CharliesDen.Domain.Common;

namespace CharliesDen.Domain.Catalog;

/// <summary>A shop section such as "Aquatic Plants" or "Miniature Orchids".</summary>
public sealed class Category : Entity
{
    private readonly List<Plant> _plants = [];

    // Required by EF Core, which materializes entities without calling our factory method.
    private Category() { }

    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }

    /// <summary>Exposed read-only so plants can only be added through <see cref="Plant.Create"/>.</summary>
    public IReadOnlyCollection<Plant> Plants => _plants.AsReadOnly();

    public static Category Create(string name, string description, int sortOrder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new Category
        {
            Name = name.Trim(),
            Slug = Common.Slug.From(name),
            Description = description.Trim(),
            SortOrder = sortOrder,
        };
    }
}
