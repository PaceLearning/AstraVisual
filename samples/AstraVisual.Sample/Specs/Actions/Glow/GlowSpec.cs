namespace AstraVisual.Sample;

/// <summary>
/// Surrounds components with a soft glow in a colour while the state plays.
/// </summary>
public sealed record GlowSpec : StepActionSpec
{
    /// <summary>The ids of the components to glow, such as cache.</summary>
    public required IReadOnlyList<string> Components { get; init; }

    /// <summary>The colour of the glow, such as green.</summary>
    public required Palette Colour { get; init; }
}
