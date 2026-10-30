using System.Text.Json.Serialization;

namespace AstraVisual.Common;

/// <summary>
/// A sticky note with a few lines written on it, filled with its colour, or yellow when it has none. A person can close it
/// down to a tab showing its first words, and open it again.
/// </summary>
public sealed record NoteSpec : ComponentSpec
{
    /// <summary>The size a note takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(160, 160);

    /// <summary>What the note says, over as many lines as it needs. At most 200 characters.</summary>
    public required string Text { get; init; }

    /// <summary>The size a closed note folds down to, in board units.</summary>
    public static readonly Size TabSize = new(150, 40);

    /// <summary>Whether the note is closed down to a tab; its size is then the tab's, and it opens back to <see cref="OpenSize"/>.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Closed { get; init; }

    /// <summary>The size the note opens back to while it is closed; without one, the default size.</summary>
    public Size? OpenSize { get; init; }
}
