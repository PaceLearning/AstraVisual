namespace AstraVisual.Common;

/// <summary>
/// A freehand pen mark a person drew on the board.
/// </summary>
public sealed record StrokeSpec : ComponentSpec
{
    /// <summary>The points the mark passes through, with a pen's pressure where it was drawn with one.</summary>
    public required IReadOnlyList<StrokePoint> Points { get; init; }
}
