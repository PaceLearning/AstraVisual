namespace AstraVisual.Sample;

/// <summary>
/// A sticky note with a few lines written on it, filled with its colour, or yellow when it has none.
/// </summary>
public sealed record NoteSpec : ComponentSpec
{
    /// <summary>The size a note takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(160, 160);

    /// <summary>What the note says, over as many lines as it needs. At most 200 characters.</summary>
    public required string Text { get; init; }
}
