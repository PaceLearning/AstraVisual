namespace AstraVisual.Sample;

/// <summary>
/// A diamond with a question in it, where a flow splits, such as "cached?" with a yes and a no going out of it.
/// </summary>
public sealed record DiamondSpec : ComponentSpec
{
    /// <summary>The size a diamond takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(200, 120);

    /// <summary>The question in the diamond, such as In cache?. At most 40 characters.</summary>
    public required string Label { get; init; }
}
