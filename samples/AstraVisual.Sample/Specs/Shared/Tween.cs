namespace AstraVisual.Sample;

/// <summary>
/// Moves a number from one value to another over a moment, easing out, for a view that counts while an effect is on.
/// The view starts it when the effect starts, shows <see cref="Value"/> while that isn't null, and stops it when the
/// view goes.
/// </summary>
/// <remarks>Builds the tween, which asks the view to draw again with <paramref name="changed"/> after each move.</remarks>
public sealed class Tween(Func<Task> changed)
{
    private static readonly TimeSpan Length = TimeSpan.FromMilliseconds(1200);
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(33);

    private readonly Func<Task> _changed = changed;
    private CancellationTokenSource? _running;

    /// <summary>The number on its way, or null while nothing moves.</summary>
    public double? Value { get; private set; }

    /// <summary>Starts moving from <paramref name="from"/> to <paramref name="to"/>.</summary>
    public void Start(double from, double to)
    {
        Stop();

        var running = new CancellationTokenSource();

        _running = running;
        _ = Move(from, to, running.Token);
    }

    /// <summary>Stops moving; the view shows its own number again.</summary>
    public void Stop()
    {
        _running?.Cancel();
        _running?.Dispose();
        _running = null;
        Value = null;
    }

    private async Task Move(double from, double to, CancellationToken token)
    {
        var frames = (int)(Length / Frame);

        try
        {
            for (var frame = 1; frame <= frames; frame++)
            {
                var eased = 1 - Math.Pow(1 - (double)frame / frames, 3);

                Value = from + (to - from) * eased;
                await _changed();
                await Task.Delay(Frame, token);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}
