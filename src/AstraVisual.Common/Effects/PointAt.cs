namespace AstraVisual.Common;

/// <summary>
/// Holds named pointers over the parts of a component while its state plays, such as lo and hi over an array, cur over
/// a chain or a name over a node of a tree. A view merges every point on it, the last pointer of a repeated name winning.
/// </summary>
/// <param name="Pointers">The pointers, each with its name, the index it points at and its colour.</param>
public sealed record PointAt(IReadOnlyList<PointerAt> Pointers) : Effect;
