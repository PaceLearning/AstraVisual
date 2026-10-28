namespace AstraVisual.Sample;

/// <summary>
/// Lowers the activation energy of a profile while the state plays, to show that a catalyst gives a lower path and
/// leaves the energy change alone.
/// </summary>
public sealed record CatalyseSpec : StepActionSpec
{
    /// <summary>The id of the profile to catalyse, such as burning.</summary>
    public required string Component { get; init; }

    /// <summary>The new barrier as a percent of the original, from 10 to 90; without one, 50.</summary>
    public int? To { get; init; }
}
