namespace AstraVisual.Sample;

/// <summary>
/// Where each node of a tree goes in the view's SVG: leaves spaced evenly left to right, each parent centred over its
/// children, levels evenly spaced top to bottom, with the nodes in level order so positions count from 1 as a pick,
/// a set or a pointer counts them. The layout is always worked out from the whole tree, never from the nodes a reveal
/// shows, so a tree that grows from state to state keeps every node in its place.
/// </summary>
/// <param name="Nodes">The nodes in level order, each with where it goes.</param>
/// <param name="Width">How wide the drawing is, in viewBox units.</param>
/// <param name="Height">How tall the drawing is, in viewBox units.</param>
public sealed record TreeLayout(IReadOnlyList<PlacedNode> Nodes, double Width, double Height)
{
    /// <summary>The radius of a node.</summary>
    public const double Radius = 18;

    private const double Slot = 56;
    private const double LevelGap = 64;
    private const double Top = 30;
    private const double Side = 28;

    /// <summary>Lays <paramref name="root"/> and everything under it out.</summary>
    public static TreeLayout Of(TreeNode root)
    {
        var entries = LevelOrder(root);
        var xs = new double[entries.Count];
        var leaves = 0;

        double Place(int index)
        {
            var children = entries.Select((entry, i) => (entry.Parent, i)).Where(each => each.Parent == index).Select(each => each.i).ToList();

            xs[index] = children.Count == 0 ? Side + Radius + leaves++ * Slot : children.Select(Place).Average();

            return xs[index];
        }

        Place(0);

        var nodes = entries.Select((entry, i) => new PlacedNode(entry.Node, i + 1, entry.Level, entry.Parent, xs[i], Top + Radius + entry.Level * LevelGap)).ToList();
        var levels = entries.Max(entry => entry.Level) + 1;

        return new TreeLayout(nodes, Side * 2 + Radius * 2 + (leaves - 1) * Slot, Top + Radius * 2 + (levels - 1) * LevelGap + 22);
    }

    /// <summary>Every node from <paramref name="root"/> down in level order, each with its level and the index of its parent, or -1 for the root.</summary>
    public static IReadOnlyList<(TreeNode Node, int Level, int Parent)> LevelOrder(TreeNode root)
    {
        var entries = new List<(TreeNode Node, int Level, int Parent)>();
        var queue = new Queue<(TreeNode Node, int Level, int Parent)>();

        queue.Enqueue((root, 0, -1));

        while (queue.Count > 0)
        {
            var (node, level, parent) = queue.Dequeue();
            var index = entries.Count;

            entries.Add((node, level, parent));

            foreach (var child in node.Children ?? [])
                queue.Enqueue((child, level + 1, index));
        }

        return entries;
    }
}

/// <summary>One node of a tree with where it goes in the drawing.</summary>
/// <param name="Node">The node.</param>
/// <param name="Position">Its position in level order, counting from 1.</param>
/// <param name="Level">Its level, the root's being 0.</param>
/// <param name="Parent">The index of its parent among the nodes in level order, or -1 for the root.</param>
/// <param name="X">The centre's place across.</param>
/// <param name="Y">The centre's place down.</param>
public sealed record PlacedNode(TreeNode Node, int Position, int Level, int Parent, double X, double Y);
