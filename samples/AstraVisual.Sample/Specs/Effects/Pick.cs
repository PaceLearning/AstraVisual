namespace AstraVisual.Sample;

/// <summary>
/// Picks out some of the parts of a component while its state plays, such as lines of code, items of a list, layers of
/// a stack, cells of an array or rows of a table, counting from 1.
/// </summary>
/// <param name="Positions">Which parts, counting from 1.</param>
public sealed record Pick(IReadOnlyList<int> Positions) : Effect;
