namespace AstraVisual.Common;

/// <summary>
/// Counts a counter up or down to a number when the state starts.
/// </summary>
public sealed record CountSpec : StepActionSpec
{
    /// <summary>The id of the counter to count, such as hits.</summary>
    public required string Component { get; init; }

    /// <summary>The number to count to.</summary>
    public required double Value { get; init; }
}
