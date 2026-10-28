using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The tree's own rules: not too many nodes, levels or children, each node with a short value, and a short label.
/// </summary>
public sealed class TreeSpecValidator : AbstractValidator<TreeSpec>
{
    /// <summary>Builds the tree rules.</summary>
    public TreeSpecValidator()
    {
        RuleFor(tree => tree.Root)
            .Must(root => TreeLayout.LevelOrder(root).Count <= 15).WithMessage("A tree can have at most 15 nodes.")
            .Must(root => TreeLayout.LevelOrder(root).All(entry => entry.Level < 4)).WithMessage("A tree can have at most 4 levels.")
            .Must(root => TreeLayout.LevelOrder(root).All(entry => (entry.Node.Children?.Count ?? 0) <= 3)).WithMessage("A tree's node can have at most 3 children.")
            .Must(root => TreeLayout.LevelOrder(root).All(entry => entry.Node.Value.Length is > 0 and <= 8)).WithMessage("A tree's node value must be 1 to 8 characters.");

        RuleFor(tree => tree.Label)
            .MaximumLength(40).WithMessage("A tree's label must be 40 characters or fewer.");
    }
}
