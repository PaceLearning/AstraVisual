namespace AstraVisual.Sample;

/// <summary>
/// Bounces components up and down once when the state starts.
/// </summary>
public sealed record BounceSpec : StepActionSpec
{
    /// <summary>The ids of the components to bounce, such as cache.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
