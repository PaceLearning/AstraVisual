using System.Text.Json.Serialization;

namespace AstraVisual.Common;

/// <summary>
/// A few short points one under another, with bullets or numbers, and a title above them.
/// </summary>
public sealed record ListSpec : ComponentSpec
{
    /// <summary>The size a list takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(240, 180);

    /// <summary>The title above the points, such as Ingredients. At most 40 characters.</summary>
    public string? Title { get; init; }

    /// <summary>The points, each a short line. At most 12, each at most 80 characters.</summary>
    public required IReadOnlyList<string> Items { get; init; }

    /// <summary>Whether the points are numbered instead of bulleted.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Numbered { get; init; }
}
