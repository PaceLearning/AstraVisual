namespace AstraVisual.Sample;

/// <summary>
/// One kind of individual in a population, with the colour its dots are drawn in.
/// </summary>
public sealed record PopulationTrait
{
    /// <summary>The trait's name in the legend, such as dark. At most 16 characters.</summary>
    public required string Name { get; init; }

    /// <summary>The colour of this trait's dots, a palette name such as yellow.</summary>
    public required Palette Colour { get; init; }

    /// <summary>The colour of a smaller core inside each dot, such as a carrier's hidden allele; without one, none.</summary>
    public Palette? Inner { get; init; }
}
