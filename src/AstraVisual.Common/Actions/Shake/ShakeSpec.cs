namespace AstraVisual.Common;

/// <summary>
/// Shakes components from side to side once when the state starts, as if saying no.
/// </summary>
public sealed record ShakeSpec : StepActionSpec
{
    /// <summary>The ids of the components to shake, such as cache.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
