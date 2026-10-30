namespace AstraVisual.Common;

/// <summary>
/// Slides a component from where it sits to another place while the state plays, through bends if it has any, once or
/// over and over: a molecule crossing a membrane, blood going round, an atom changing partners.
/// </summary>
public sealed record MoveSpec : StepActionSpec
{
    /// <summary>The id of the component that moves, such as glucose.</summary>
    public required string Component { get; init; }

    /// <summary>Where the component's top left corner ends up.</summary>
    public required Point To { get; init; }

    /// <summary>The points the path bends through on the way, in order. At most 6.</summary>
    public IReadOnlyList<Point>? Via { get; init; }

    /// <summary>How long one trip takes, in seconds, from 0.3 to 10; without one, 1.6.</summary>
    public double? Seconds { get; init; }

    /// <summary>Whether the trip plays again and again while the state plays, snapping back to the start each time.</summary>
    public bool Repeat { get; init; }
}
