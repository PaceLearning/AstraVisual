namespace AstraVisual.Common;

/// <summary>
/// The tint one part of a view takes: its colour and look, as the class and the CSS variables the view puts on the
/// part's element. Views style <c>tint-fill</c>, <c>tint-ring</c> and <c>tint-faint</c> with <c>--tint</c> and
/// <c>--tint-fill</c>, and give the tinted properties a 300 ms transition so a change of tint cross fades.
/// </summary>
/// <param name="Colour">The colour the part takes.</param>
/// <param name="Look">How the part takes it.</param>
public sealed record PartTint(Palette Colour, TintLook Look)
{
    /// <summary>The class for the part's element, such as tint-ring.</summary>
    public string Class => $"tint-{Look.ToString().ToLowerInvariant()}";

    /// <summary>The inline style that sets the part's colour and its light fill.</summary>
    public string Style
    {
        get
        {
            var name = Colour.ToString().ToLowerInvariant();

            return $"--tint: var(--av-palette-{name}); --tint-fill: var(--av-palette-{name}-fill);";
        }
    }

    /// <summary>The tint of each part among <paramref name="effects"/>, by position from 1, the later tint winning on a part.</summary>
    public static IReadOnlyDictionary<int, PartTint> Of(IEnumerable<Effect> effects)
    {
        return effects.OfType<Tinted>()
            .SelectMany(tinted => tinted.Positions.Select(position => (position, Tint: new PartTint(tinted.Colour, tinted.Look))))
            .GroupBy(each => each.position)
            .ToDictionary(group => group.Key, group => group.Last().Tint);
    }
}
