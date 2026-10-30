namespace AstraVisual.Common;

/// <summary>
/// Says which parts of a component are there while its state plays, counting from 1 as a pick does, for a structure
/// that grows: the calls made so far in a call tree, the nodes of a list before an insert, the cells of a filling
/// queue. A view merges every reveal on it as a union, and shows every part when there is none.
/// </summary>
/// <param name="Positions">The parts that are there, counting from 1; may be empty.</param>
/// <param name="Ghost">Whether the parts not listed are drawn faint and dashed instead of left out.</param>
public sealed record Revealed(IReadOnlyList<int> Positions, bool Ghost) : Effect;
