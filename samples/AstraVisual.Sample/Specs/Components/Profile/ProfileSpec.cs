namespace AstraVisual.Sample;

/// <summary>
/// The energy picture of a reaction: a reaction profile with reactants and products on ledges, a hump between them,
/// and the activation energy and the energy change bracketed with arrows.
/// </summary>
public sealed record ProfileSpec : ComponentSpec
{
    /// <summary>The size a profile takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(360, 260);

    /// <summary>The label above the left ledge, such as CH4 + 2 O2. At most 20 characters.</summary>
    public required string Reactants { get; init; }

    /// <summary>The label above the right ledge, such as CO2 + 2 H2O. At most 20 characters.</summary>
    public required string Products { get; init; }

    /// <summary>Where the products sit relative to the reactants, from -100 to 100 as a percent of the plot height; negative is exothermic.</summary>
    public required int Delta { get; init; }

    /// <summary>How high the hump rises above the reactants, from 10 to 100 as a percent of the plot height.</summary>
    public required int Barrier { get; init; }

    /// <summary>A name under the axes, such as exothermic. At most 40 characters.</summary>
    public string? Label { get; init; }
}
