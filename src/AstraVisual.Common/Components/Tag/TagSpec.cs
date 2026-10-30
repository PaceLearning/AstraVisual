namespace AstraVisual.Common;

/// <summary>
/// A small pill with a word or two on it, filled in its colour, for a status, a version or a category.
/// </summary>
public sealed record TagSpec : ComponentSpec
{
    /// <summary>The size a tag takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(120, 36);

    /// <summary>The word or two on the tag, such as beta. At most 24 characters.</summary>
    public required string Text { get; init; }
}
