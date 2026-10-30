using System.Globalization;

namespace AstraVisual.Common;

/// <summary>
/// The values a view shows for its parts, by key: the ones its spec gives with every <see cref="SetValues"/> of the
/// state merged over them in order. It remembers what the view last showed, so a part whose value just changed can
/// flash: the view keys that part's element with <see cref="Key"/>, which changes with each flash so the element is
/// made again and its animation runs again. Nothing flashes the first time the view shows.
/// </summary>
public sealed class ShownValues
{
    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _runs = new(StringComparer.Ordinal);
    private bool _shown;

    /// <summary>The value shown for <paramref name="key"/>, or "" when there is none.</summary>
    public string this[string key] => _values.GetValueOrDefault(key, "");

    /// <summary>The keys of a list's items, counting from 0, as the index shown under each.</summary>
    public static IEnumerable<KeyValuePair<string, string>> Indexed(IEnumerable<string> items)
    {
        return items.Select((item, i) => KeyValuePair.Create(i.ToString(CultureInfo.InvariantCulture), item));
    }

    /// <summary>
    /// Takes the values the spec gives in <paramref name="own"/> with the sets among <paramref name="effects"/> merged
    /// over them, noting each key whose value differs from what was shown before.
    /// </summary>
    public void Show(IEnumerable<KeyValuePair<string, string>> own, IEnumerable<Effect> effects)
    {
        var next = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var (key, value) in own)
            next[key] = value;

        foreach (var set in effects.OfType<SetValues>())
        {
            foreach (var (key, value) in set.Values.Where(pair => next.ContainsKey(pair.Key)))
                next[key] = value;
        }

        foreach (var (key, value) in next)
        {
            if (_shown && _values.TryGetValue(key, out var before) && before != value)
                _runs[key] = Run(key) + 1;
        }

        _values.Clear();

        foreach (var (key, value) in next)
            _values[key] = value;

        _shown = true;
    }

    /// <summary>How many times the part at <paramref name="key"/> has flashed.</summary>
    public int Run(string key)
    {
        return _runs.GetValueOrDefault(key);
    }

    /// <summary>Whether the part at <paramref name="key"/> has ever changed, so its element carries the flash animation.</summary>
    public bool Flashing(string key)
    {
        return Run(key) > 0;
    }

    /// <summary>The key for the element of the part at <paramref name="key"/>, which changes with each flash.</summary>
    public string Key(string key)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{key}:{Run(key)}");
    }
}
