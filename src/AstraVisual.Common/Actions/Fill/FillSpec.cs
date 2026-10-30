namespace AstraVisual.Common;

/// <summary>
/// Fills a progress bar to a value, from 0 to 100, while the state plays.
/// </summary>
public sealed record FillSpec : StepActionSpec
{
    /// <summary>The id of the progress bar to fill, such as hits.</summary>
    public required string Component { get; init; }

    /// <summary>How full the bar gets, from 0 to 100.</summary>
    public required double Value { get; init; }
}
