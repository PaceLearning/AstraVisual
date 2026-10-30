namespace AstraVisual.Common;

/// <summary>
/// The pointers a view shows, merged from every <see cref="PointAt"/> of the state, and the ones that just left, kept
/// for a moment so they can fade out. A pointer that stays between states keeps its element, so its place can slide.
/// </summary>
/// <remarks>Builds the tracker, which asks the view to draw again with <paramref name="changed"/> once the leaving pointers are gone.</remarks>
public sealed class PointerTracker(Func<Task> changed)
{
    private static readonly TimeSpan Fade = TimeSpan.FromMilliseconds(400);

    private readonly Func<Task> _changed = changed;
    private CancellationTokenSource? _clearing;

    /// <summary>The pointers shown now, one per name.</summary>
    public IReadOnlyList<PointerAt> Shown { get; private set; } = [];

    /// <summary>The pointers that just left, still drawn while they fade.</summary>
    public IReadOnlyList<PointerAt> Leaving { get; private set; } = [];

    /// <summary>Takes the pointers among <paramref name="effects"/>, noting which of the ones shown before are gone.</summary>
    public void Show(IEnumerable<Effect> effects)
    {
        var pointers = effects.OfType<PointAt>().SelectMany(point => point.Pointers).GroupBy(pointer => pointer.Name, StringComparer.Ordinal).Select(group => group.Last()).ToList();
        var names = pointers.Select(pointer => pointer.Name).ToHashSet(StringComparer.Ordinal);
        var left = Shown.Where(pointer => !names.Contains(pointer.Name)).ToList();

        Shown = pointers;
        Leaving = [.. Leaving.Where(pointer => !names.Contains(pointer.Name)), .. left];

        if (left.Count == 0)
            return;

        Stop();

        var clearing = new CancellationTokenSource();

        _clearing = clearing;
        _ = Clear(clearing.Token);
    }

    /// <summary>How many earlier pointers in <paramref name="pointers"/> share the index of the one at <paramref name="at"/>, so they can stack.</summary>
    public static int Level(IReadOnlyList<PointerAt> pointers, int at)
    {
        return pointers.Take(at).Count(pointer => pointer.Index == pointers[at].Index);
    }

    /// <summary>The CSS colour of <paramref name="pointer"/>: its palette colour, or the accent.</summary>
    public static string ColourOf(PointerAt pointer)
    {
        return pointer.Colour is { } colour ? $"var(--av-palette-{colour.ToString().ToLowerInvariant()})" : "var(--av-accent)";
    }

    /// <summary>Stops waiting for the leaving pointers to fade, when the view goes.</summary>
    public void Stop()
    {
        _clearing?.Cancel();
        _clearing?.Dispose();
        _clearing = null;
    }

    private async Task Clear(CancellationToken token)
    {
        try
        {
            await Task.Delay(Fade, token);
            Leaving = [];
            await _changed();
        }
        catch (OperationCanceledException)
        {
        }
    }
}
