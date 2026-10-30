using System.Text.Json.Serialization;

namespace AstraVisual.Common;

/// <summary>
/// Words written straight on the board, with nothing around them: a heading, a label, a line of explanation.
/// </summary>
public sealed record TextSpec : ComponentSpec
{
    /// <summary>The size a text takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(240, 60);

    /// <summary>The words, over as many lines as they need. At most 300 characters.</summary>
    public required string Text { get; init; }

    /// <summary>How big the words are; without one, medium.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public TextScale Scale { get; init; }

    /// <summary>Which way the words line up in their box; without one, centred.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public TextAlign Align { get; init; }
}
