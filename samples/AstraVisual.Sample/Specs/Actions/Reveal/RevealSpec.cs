namespace AstraVisual.Sample;

/// <summary>
/// Says which parts of a tree, a chain or an array are there while the state plays, for a structure that grows: the
/// calls made so far, a list before an insert, a filling queue. A state without one shows every part.
/// </summary>
public sealed record RevealSpec : StepActionSpec
{
    /// <summary>The id of the tree, chain or array, such as calltree.</summary>
    public required string Component { get; init; }

    /// <summary>The parts that are there, counting from 1 as a pick does; may be empty. At most 16.</summary>
    public required IReadOnlyList<int> Positions { get; init; }

    /// <summary>Whether the parts not listed are drawn faint and dashed, for "these are coming", instead of left out.</summary>
    public bool Ghost { get; init; }
}
