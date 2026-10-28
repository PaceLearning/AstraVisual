namespace AstraVisual.Sample;

/// <summary>
/// Brings the atoms of a dot and cross diagram together while the state plays, so the shared pairs form where the
/// circles overlap, showing sharing as something that happens.
/// </summary>
public sealed record JoinSpec : StepActionSpec
{
    /// <summary>The id of the dot and cross diagram, such as sharing.</summary>
    public required string Component { get; init; }

    /// <summary>How long the coming together takes, in seconds, from 0.5 to 5; without one, 1.2.</summary>
    public double? Seconds { get; init; }
}
