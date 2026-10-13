using CharliesDen.Domain.Catalog;

namespace CharliesDen.Application.Catalog;

/// <summary>
/// Converts between the [Flags] value stored in the database and the simple
/// list the API exposes (["Aquarium","Paludarium"] is friendlier to JavaScript
/// than the number 5 or the string "Aquarium, Paludarium").
/// </summary>
public static class PlantEnvironmentExtensions
{
    private static readonly PlantEnvironment[] SingleFlags =
        Enum.GetValues<PlantEnvironment>().Where(e => e != PlantEnvironment.None).ToArray();

    public static IReadOnlyList<PlantEnvironment> ToFlagList(this PlantEnvironment environments) =>
        SingleFlags.Where(flag => environments.HasFlag(flag)).ToArray();

    public static PlantEnvironment Combine(this IEnumerable<PlantEnvironment> environments) =>
        environments.Aggregate(PlantEnvironment.None, (all, next) => all | next);
}
