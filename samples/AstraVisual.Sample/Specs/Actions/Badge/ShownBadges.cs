using System.Globalization;

namespace AstraVisual.Sample;

/// <summary>
/// The badges a view shows on its parts, gathered from every <see cref="Badged"/> of the state, the later winning on a
/// part. It remembers what the view showed before: a badge that was not there pops in, and one whose text changed
/// flashes, its element keyed with <see cref="ShownBadge.Key"/> so it is made again for each flash. Nothing animates
/// the first time the view shows, and a redraw within the same state keeps the animations it started.
/// </summary>
public sealed class ShownBadges
{
    private readonly Dictionary<int, int> _runs = [];
    private IReadOnlyDictionary<int, ShownBadge> _badges = new Dictionary<int, ShownBadge>();
    private bool _shown;
    private string? _state;

    /// <summary>The badge on the part at <paramref name="part"/>, counting from 1, or null when it has none.</summary>
    public ShownBadge? this[int part] => _badges.GetValueOrDefault(part);

    /// <summary>
    /// Takes the badges among <paramref name="effects"/> in the state named <paramref name="state"/>, noting which are new
    /// and which changed.
    /// </summary>
    public void Show(IEnumerable<Effect> effects, string? state)
    {
        var next = effects.OfType<Badged>()
            .SelectMany(badged => badged.Badges.Select(badge => (badge.Part, badge.Text, badged.Colour)))
            .GroupBy(each => each.Part)
            .ToDictionary(group => group.Key, group => group.Last());
        var same = _shown && state == _state &&next.Count == _badges.Count && next.All(pair => _badges.TryGetValue(pair.Key, out var before) && before.Text == pair.Value.Text && before.Colour == pair.Value.Colour);

        if (same)
            return;

        foreach (var part in next.Keys.Where(part => _shown && _badges.TryGetValue(part, out var before) && before.Text != next[part].Text))
            _runs[part] = _runs.GetValueOrDefault(part) + 1;

        _badges = next.ToDictionary(pair => pair.Key, pair => new ShownBadge(pair.Key, pair.Value.Text, pair.Value.Colour, Popping(pair.Key), Flashing(pair.Key, pair.Value.Text), _runs.GetValueOrDefault(pair.Key)));
        _shown = true;
        _state = state;
    }

    private bool Popping(int part)
    {
        return _shown && !_badges.ContainsKey(part);
    }

    private bool Flashing(int part, string text)
    {
        return _shown && _badges.TryGetValue(part, out var before) && before.Text != text;
    }
}

/// <summary>
/// One badge as a view shows it: its part, text and colour, and whether it just popped in or just changed.
/// </summary>
/// <param name="Part">The part it is on, counting from 1.</param>
/// <param name="Text">The text.</param>
/// <param name="Colour">The colour, or null for the accent.</param>
/// <param name="Popping">Whether it was not there in the state before, so it pops in.</param>
/// <param name="Flashing">Whether its text changed from the state before, so it flashes.</param>
/// <param name="Run">How many times its text has changed, for its element's key.</param>
public sealed record ShownBadge(int Part, string Text, Palette? Colour, bool Popping, bool Flashing, int Run)
{
    /// <summary>The key for the badge's element, which changes each time its text changes.</summary>
    public string Key => string.Create(CultureInfo.InvariantCulture, $"badge{Part}:{Run}");

    /// <summary>The classes for the badge's element: popping or flashing when it just arrived or changed.</summary>
    public string Class => Popping ? "popping" : Flashing ? "changed" : "";

    /// <summary>The inline style that sets the badge's colour and its light fill.</summary>
    public string Style => Colour is { } colour
        ? $"--badge: var(--av-palette-{colour.ToString().ToLowerInvariant()}); --badge-fill: var(--av-palette-{colour.ToString().ToLowerInvariant()}-fill);"
        : "--badge: var(--av-accent); --badge-fill: var(--av-accent-soft);";
}
