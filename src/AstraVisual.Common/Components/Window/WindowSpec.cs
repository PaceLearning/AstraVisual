using System.Text.Json.Serialization;

namespace AstraVisual.Common;

/// <summary>
/// A browser window, a phone or a terminal, with some words on its screen, to show what a person sees.
/// </summary>
public sealed record WindowSpec : ComponentSpec
{
    /// <summary>The size a window takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(320, 220);

    /// <summary>What the window looks like; without one, a browser.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public WindowKind Kind { get; init; }

    /// <summary>What is in the title bar: a browser's address, a phone's app name, a terminal's name. At most 60 characters.</summary>
    public string? Title { get; init; }

    /// <summary>The words on the screen, over as many lines as they need; a terminal puts a prompt before each. At most 600 characters.</summary>
    public required string Body { get; init; }
}
