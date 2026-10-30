namespace AstraVisual.Common;

/// <summary>
/// A number in a circle beside a component while its state plays, to say which comes first, second and third.
/// </summary>
public sealed record NumberSpec : StepActionSpec
{
    /// <summary>The size of the circle, in board units.</summary>
    public static readonly Size DefaultSize = new(44, 44);

    /// <summary>The component the number is on, such as "cache", or a place.</summary>
    public required Anchor At { get; init; }

    /// <summary>The number in the circle, from 1 to 99.</summary>
    public required int Value { get; init; }
}
