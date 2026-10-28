namespace AstraVisual.Sample;

/// <summary>
/// A small bar chart: one bar per label, as tall as its value, to compare a few numbers at a glance.
/// </summary>
public sealed record BarsSpec : ComponentSpec
{
    /// <summary>The size a bar chart takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(300, 200);

    /// <summary>The name under each bar, in order. At most 8, each at most 16 characters.</summary>
    public required IReadOnlyList<string> Labels { get; init; }

    /// <summary>The height of each bar, one per label, 0 or more.</summary>
    public required IReadOnlyList<double> Values { get; init; }

    /// <summary>The value a full-height bar stands for; without one, the biggest value.</summary>
    public double? Max { get; init; }

    /// <summary>A name above the chart, such as read time in ms. At most 40 characters.</summary>
    public string? Title { get; init; }
}
