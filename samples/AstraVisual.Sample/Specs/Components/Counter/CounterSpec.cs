namespace AstraVisual.Sample;

/// <summary>
/// One big number with its unit beside it and a label under it, for a measurement worth staring at, such as 10 ms.
/// </summary>
public sealed record CounterSpec : ComponentSpec
{
    /// <summary>The size a counter takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(180, 120);

    /// <summary>The number shown.</summary>
    public required double Value { get; init; }

    /// <summary>The unit after the number, such as ms. At most 12 characters.</summary>
    public string? Unit { get; init; }

    /// <summary>What the number is, under it, such as disk read. At most 40 characters.</summary>
    public string? Label { get; init; }
}
