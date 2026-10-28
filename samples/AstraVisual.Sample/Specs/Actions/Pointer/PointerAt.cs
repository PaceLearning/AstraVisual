namespace AstraVisual.Sample;

/// <summary>
/// One named pointer over a part of a component, such as lo over cell 5 of an array.
/// </summary>
public sealed record PointerAt
{
    /// <summary>The name shown, such as lo, i or cur. At most 8 characters.</summary>
    public required string Name { get; init; }

    /// <summary>
    /// Which part it points at, counted the way the component shows: from 0 for an array or a chain, where -1 and the
    /// item count sit just outside the ends, and from 1 in level order for a tree.
    /// </summary>
    public required int Index { get; init; }

    /// <summary>The pointer's colour; without one, the accent.</summary>
    public Palette? Colour { get; init; }
}
