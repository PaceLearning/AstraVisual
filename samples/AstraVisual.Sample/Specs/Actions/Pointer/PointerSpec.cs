using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Holds named pointers over the parts of an array, a chain or a tree while the state plays: i and j over an array, lo,
/// mid and hi in a binary search, cur walking a linked list, a name over a node of a tree.
/// </summary>
public sealed record PointerSpec : StepActionSpec
{
    /// <summary>The id of the array, chain or tree the pointers are over, such as a.</summary>
    public required string Component { get; init; }

    /// <summary>The pointers, each with its name, index and colour. At most 4.</summary>
    public required IReadOnlyList<PointerAt> Pointers { get; init; }
}
