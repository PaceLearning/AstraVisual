namespace AstraVisual.Common;

/// <summary>
/// A simple line drawing of a thing, such as a server, a cloud or a padlock, with a short label under it.
/// </summary>
public sealed record IconSpec : ComponentSpec
{
    /// <summary>The size an icon takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(120, 120);

    /// <summary>Which picture.</summary>
    public required IconKind Icon { get; init; }

    /// <summary>A short label under the picture, such as API. At most 30 characters.</summary>
    public string? Label { get; init; }
}
