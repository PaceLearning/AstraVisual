namespace AstraVisual;

/// <summary>
/// Shows something travelling along a line while its state plays: the canvas draws a row of dots in the line's colour
/// that move along the line's path, through every point it bends or curves through, and stop when the effect ends. Only
/// the dots are painted each frame, never the whole board. A person who asked their system for reduced motion sees the
/// dots standing still. It works on any line, without the line's label view reacting to it.
/// </summary>
/// <remarks>
/// An app applies it from its own step action with <c>StepEffects.Applies</c>, such as a <c>"flow"</c> action with a
/// line id that applies <c>new Flowing(flow.Direction, flow.Speed)</c>. With <c>"keep"</c> on that action the line keeps
/// flowing in later states, until a later flow on the same line replaces it.
/// </remarks>
/// <param name="Direction">Which way the dots travel; forward goes from the line's start to its end.</param>
/// <param name="Speed">How fast the dots travel, in board units per second, from 10 to 1000.</param>
public sealed record Flowing(FlowDirection Direction = FlowDirection.Forward, double Speed = Flowing.DefaultSpeed) : Effect, ILineEffect
{
    /// <summary>The speed a flow travels at when none is given, in board units per second.</summary>
    public const double DefaultSpeed = 80;

    /// <summary>The slowest a flow may travel, in board units per second.</summary>
    public const double LeastSpeed = 10;

    /// <summary>The fastest a flow may travel, in board units per second.</summary>
    public const double MostSpeed = 1000;
}
