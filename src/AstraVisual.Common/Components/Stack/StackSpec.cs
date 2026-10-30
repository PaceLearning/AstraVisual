namespace AstraVisual.Common;

/// <summary>
/// Layers piled one on another, the top one first, for things that sit on each other: the layers of a network, of an
/// app, or of a cake.
/// </summary>
public sealed record StackSpec : ComponentSpec
{
    /// <summary>The size a stack takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(220, 200);

    /// <summary>The layers from the top down, each a short name. At most 10, each at most 30 characters.</summary>
    public required IReadOnlyList<string> Layers { get; init; }

    /// <summary>A name under the pile, such as OSI model. At most 40 characters.</summary>
    public string? Label { get; init; }
}
