namespace AstraVisual.Common;

/// <summary>
/// A big box drawn around other components to group them, with a name in its corner, such as "Backend" around the
/// servers. It is listed before the components it holds, so they are drawn on top of it.
/// </summary>
public sealed record FrameSpec : ComponentSpec
{
    /// <summary>The size a frame takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(400, 300);

    /// <summary>The name in the frame's top left corner, such as Backend. At most 40 characters.</summary>
    public string? Label { get; init; }
}
