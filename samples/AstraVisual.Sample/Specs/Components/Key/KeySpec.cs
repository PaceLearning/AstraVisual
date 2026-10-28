namespace AstraVisual.Sample;

/// <summary>
/// Keyboard keys drawn as keycaps, such as Ctrl+S, for a shortcut someone presses.
/// </summary>
public sealed record KeySpec : ComponentSpec
{
    /// <summary>The size a key takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(160, 56);

    /// <summary>The keys, joined with +, such as Ctrl+Shift+P; each key is drawn as its own keycap. At most 40 characters.</summary>
    public required string Keys { get; init; }
}
