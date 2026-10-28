namespace AstraVisual.Sample;

/// <summary>
/// Makes components breathe, growing and shrinking a little over and over, while the state plays.
/// </summary>
public sealed record PulseSpec : StepActionSpec
{
    /// <summary>The ids of the components to pulse, such as cache.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
