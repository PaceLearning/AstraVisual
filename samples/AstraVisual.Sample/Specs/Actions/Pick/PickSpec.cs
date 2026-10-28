namespace AstraVisual.Sample;

/// <summary>
/// Picks out some parts of a component while the state plays: lines of a code box, items of a list, layers of a stack,
/// cells of an array, rows of a table or bars of a chart, counting from 1.
/// </summary>
public sealed record PickSpec : StepActionSpec
{
    /// <summary>The id of the component whose parts are picked, such as lookup.</summary>
    public required string Component { get; init; }

    /// <summary>Which parts, counting from 1, such as [2, 3].</summary>
    public required IReadOnlyList<int> Positions { get; init; }
}
