namespace AstraVisual.Common;

/// <summary>
/// The parts a view shows while only some are there yet: the union of every <see cref="Revealed"/> of the state, or
/// every part when the state has none. It remembers what the view showed before, so a part that was not shown in the
/// state before can fade in. A draw within the same state that shows the same parts keeps the parts that are arriving,
/// so a redraw for something else does not cut their animation short.
/// </summary>
public sealed class RevealedParts
{
    private IReadOnlySet<int>? _listed;
    private IReadOnlySet<int>? _before;
    private IReadOnlySet<int> _arriving = new HashSet<int>();
    private string? _state;

    /// <summary>Whether the parts not listed are drawn faint and dashed instead of left out.</summary>
    public bool Ghost { get; private set; }

    /// <summary>Whether the part at <paramref name="position"/>, counting from 1, is there.</summary>
    public bool Shows(int position)
    {
        return _listed is null || _listed.Contains(position);
    }

    /// <summary>Whether the part at <paramref name="position"/> is drawn at all, as itself or as a ghost.</summary>
    public bool Draws(int position)
    {
        return Ghost || Shows(position);
    }

    /// <summary>Whether the part at <paramref name="position"/> is drawn as a ghost, faint and dashed.</summary>
    public bool Ghosted(int position)
    {
        return Ghost && !Shows(position);
    }

    /// <summary>Whether the part at <paramref name="position"/> was not shown in the state before and fades in.</summary>
    public bool Arriving(int position)
    {
        return _arriving.Contains(position);
    }

    /// <summary>
    /// Takes the reveals among <paramref name="effects"/> for a component of <paramref name="count"/> parts in the state
    /// named <paramref name="state"/>, noting the parts that were not shown before.
    /// </summary>
    public void Show(IEnumerable<Effect> effects, int count, string? state)
    {
        var reveals = effects.OfType<Revealed>().ToList();
        var listed = reveals.Count == 0 ? null : reveals.SelectMany(reveal => reveal.Positions).ToHashSet();
        var now = Enumerable.Range(1, count).Where(position => listed is null || listed.Contains(position)).ToHashSet();
        var same = state == _state &&_before is not null && _before.SetEquals(now);

        _listed = listed;
        Ghost = reveals.Any(reveal => reveal.Ghost);

        if (same)
            return;

        _arriving = _before is null ? new HashSet<int>() : now.Except(_before).ToHashSet();
        _before = now;
        _state = state;
    }
}
