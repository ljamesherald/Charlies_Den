namespace CharliesDen.Domain.Catalog;

/// <summary>How the plant ships.</summary>
public enum PlantFormat
{
    /// <summary>Sterile lab-grown plantlets in agar: pest-free, snail-free, algae-free.</summary>
    TissueCultureCup = 1,
    Potted = 2,
    BareRoot = 3,
    /// <summary>A portion or mat, typical for mosses and carpeting plants.</summary>
    Portion = 4,
}

public enum CareLevel
{
    Easy = 1,
    Moderate = 2,
    Advanced = 3,
}

public enum LightLevel
{
    Low = 1,
    Medium = 2,
    High = 3,
}

/// <summary>
/// Where the plant can be kept. A [Flags] enum lets one plant belong to several
/// environments at once while still being stored in a single int column:
/// Anubias works in an aquarium AND a paludarium, so it is Aquarium | Paludarium (= 5).
/// </summary>
[Flags]
public enum PlantEnvironment
{
    None = 0,
    Aquarium = 1,
    Terrarium = 2,
    Paludarium = 4,
    Vivarium = 8,
}
