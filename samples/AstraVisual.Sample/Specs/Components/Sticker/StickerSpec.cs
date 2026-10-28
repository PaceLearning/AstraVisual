namespace AstraVisual.Sample;

/// <summary>
/// One big emoji stuck on the board, for a feeling or a thing with no other picture.
/// </summary>
public sealed record StickerSpec : ComponentSpec
{
    /// <summary>The size a sticker takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(100, 100);

    /// <summary>The emoji, such as a rocket. One emoji, or at most a few characters.</summary>
    public required string Emoji { get; init; }
}
