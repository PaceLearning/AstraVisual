namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a tree is for and what its fields mean.
/// </summary>
public sealed class TreeSpecDescriptor : SpecDescriptor<TreeSpec>
{
    /// <summary>Describes the tree and gives an example.</summary>
    public TreeSpecDescriptor()
    {
        Describe("A tree of nodes drawn as sketched circles in its colour, parents over children, laid out tidily: a binary search tree, a tree of recursive calls, a file system, a DOM. Default size 360 by 240; the drawing scales to the box. Nodes count from 1 in level order (the root is 1, its children 2, 3 and so on). A state can pick nodes out of it in an order (each picked node fills in the colour and wears a badge with its place in the pick list, so a pick reads as a visit order), set node values (by position) and hold pointers over nodes (by position). A reveal says which nodes are there yet, for a call tree that grows call by call: the layout is worked out from the whole tree and never changes, so nodes do not move as others appear, a node not revealed is left out with the edge into it, and one just revealed fades in as its edge draws from the parent. A tint colours nodes by state (fill, ring or faint) in place of the pick's fill, keeping the pick's order badge and pulse. A badge writes a short value below right of a node, such as what the call returned, while the node keeps its own value. Without an outline.");
        Field(tree => tree.Root, "The root, { \"value\": ..., \"children\": [ ... ] } with the nodes under it nested the same way, left to right; a leaf leaves children out. Values are text of at most 8 characters. At most 15 nodes in all, 3 children per node and 4 levels.");
        Field(tree => tree.Label, "A name above the tree, such as binary search tree. At most 40 characters.");
        Field(tree => tree.Numbered, "true to show each node's level order position, from 1, as a tiny number beside it, so the reader sees what a pick, a set or a pointer counts.");
        Example(new TreeSpec { Id = "bst", At = new Point(560, 80), Size = new Size(400, 260), Colour = Palette.Violet, Label = "binary search tree", Root = new TreeNode { Value = "8", Children = [new TreeNode { Value = "3", Children = [new TreeNode { Value = "1" }, new TreeNode { Value = "6" }] }, new TreeNode { Value = "10", Children = [new TreeNode { Value = "14" }] }] } });
    }
}
