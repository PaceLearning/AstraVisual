namespace AstraVisual.Sample;

/// <summary>
/// Pops components' words in from nothing when the state starts, as if they just arrived.
/// </summary>
public sealed record AppearSpec : StepActionSpec
{
    /// <summary>The ids of the components to pop in, such as cache.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
