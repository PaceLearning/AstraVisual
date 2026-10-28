using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// Cells in a row or a column with a value in each and its index under it, for an array, a queue, a list in memory.
/// </summary>
public sealed record ArraySpec : ComponentSpec
{
    /// <summary>The size an array takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(320, 110);

    /// <summary>The values in the cells, in order. At most 16, each at most 12 characters.</summary>
    public required IReadOnlyList<string> Items { get; init; }

    /// <summary>Which way the cells run; without one, a row.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Direction Direction { get; init; }

    /// <summary>A name for the whole thing, such as queue. At most 40 characters.</summary>
    public string? Label { get; init; }
}
