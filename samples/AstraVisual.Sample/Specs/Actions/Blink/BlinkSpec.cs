namespace AstraVisual.Sample;

/// <summary>
/// Blinks components on and off while the state plays, like a warning light.
/// </summary>
public sealed record BlinkSpec : StepActionSpec
{
    /// <summary>The ids of the components to blink, such as alarm.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
