using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Writes a few characters on some parts of a tree, a chain, an array or a call stack while the state plays, beside
/// each part's own text: a returned value on a call's node, a count on a cell, seen on a graph node.
/// </summary>
public sealed record BadgeSpec : StepActionSpec
{
    /// <summary>The id of the tree, chain, array or calls, such as calltree.</summary>
    public required string Component { get; init; }

    /// <summary>The badges, each its part and its text. At least 1, at most 16, parts unique.</summary>
    public required IReadOnlyList<PartBadge> Badges { get; init; }

    /// <summary>The colour of every badge of the action; without one, the accent.</summary>
    public Palette? Colour { get; init; }
}
