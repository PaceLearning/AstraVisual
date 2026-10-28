namespace AstraVisual.Sample;

/// <summary>
/// One node of a tree: its value and the nodes under it.
/// </summary>
public sealed record TreeNode
{
    /// <summary>The value shown in the node. At most 8 characters.</summary>
    public required string Value { get; init; }

    /// <summary>The nodes under it, left to right, when it has any. At most 3.</summary>
    public IReadOnlyList<TreeNode>? Children { get; init; }
}
