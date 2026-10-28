namespace AstraVisual.Sample;

/// <summary>
/// Crosses components out with two red strokes while the state plays, for something wrong or gone.
/// </summary>
public sealed record StrikeSpec : StepActionSpec
{
    /// <summary>The ids of the components to cross out, such as old-server.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
