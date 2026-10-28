using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// A quantity over time as a line that a state reveals point by point, with marks for the events that turned it: the
/// shape of a story such as an S curve or a rise and fall, told without showing the ending first.
/// </summary>
public sealed record TrendSpec : ComponentSpec
{
    /// <summary>The size a trend takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(480, 260);

    /// <summary>The points along the bottom, such as generation numbers or years: 2 to 12, each at most 8 characters.</summary>
    public required IReadOnlyList<string> Labels { get; init; }

    /// <summary>The value at each point, one per label, each from 0 to the max.</summary>
    public required IReadOnlyList<double> Values { get; init; }

    /// <summary>The value at the top of the axis, above 0; without one, the largest value.</summary>
    public double? Max { get; init; }

    /// <summary>Written after the values, such as %. At most 6 characters.</summary>
    public string? Unit { get; init; }

    /// <summary>A name above the chart. At most 40 characters.</summary>
    public string? Title { get; init; }

    /// <summary>Whether every point shows from the start, so a pick brightens some and dims the rest.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Filled { get; init; }

    /// <summary>Marks for the events that turned the line, at most 3, each shown once its point is shown.</summary>
    public IReadOnlyList<TrendEvent>? Events { get; init; }
}
