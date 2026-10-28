namespace AstraVisual.Sample;

/// <summary>
/// A tree of nodes, parents over children: a binary search tree, a tree of recursive calls, a file system, a DOM. A
/// state visits nodes in an order with a pick.
/// </summary>
public sealed record TreeSpec : ComponentSpec
{
    /// <summary>The size a tree takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(360, 240);

    /// <summary>The root, with the nodes under it nested in it. At most 15 nodes in all, 3 children per node and 4 levels.</summary>
    public required TreeNode Root { get; init; }

    /// <summary>A name above the tree, such as binary search tree. At most 40 characters.</summary>
    public string? Label { get; init; }

    /// <summary>Whether each node shows its level order position, from 1, beside it.</summary>
    public bool Numbered { get; init; }
}
