namespace AstraVisual.Common;

/// <summary>
/// Types a text out a few characters at a time, for a view whose words appear one by one while <see cref="Typewrite"/>
/// is on. The view starts it when the effect starts, shows <see cref="Shown"/> in place of its text while that isn't
/// null, and stops it when the effect ends or the view goes.
/// </summary>
/// <remarks>Builds the typing, which asks the view to draw again with <paramref name="changed"/> after each few characters.</remarks>
public sealed class Typing(Func<Task> changed)
{
    private static readonly TimeSpan Length = TimeSpan.FromMilliseconds(1600);
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(33);

    private readonly Func<Task> _changed = changed;
    private CancellationTokenSource? _running;

    /// <summary>The characters typed so far, or null while nothing is being typed.</summary>
    public string? Shown { get; private set; }

    /// <summary>Starts typing <paramref name="text"/> out, over about a second and a half.</summary>
    public void Start(string text)
    {
        Stop();

        var running = new CancellationTokenSource();

        _running = running;
        _ = Type(text, running.Token);
    }

    /// <summary>Stops typing and shows the whole text again.</summary>
    public void Stop()
    {
        _running?.Cancel();
        _running?.Dispose();
        _running = null;
        Shown = null;
    }

    private async Task Type(string text, CancellationToken token)
    {
        var frames = (int)(Length / Frame);

        try
        {
            for (var frame = 1; frame <= frames; frame++)
            {
                Shown = text[..(text.Length * frame / frames)];
                await _changed();
                await Task.Delay(Frame, token);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}
