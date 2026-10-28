namespace AstraVisual;

/// <summary>
/// Moves a component so its top left corner sits at <see cref="To"/> while its state plays. The view's box and the canvas
/// outline slide there over half a second, lines anchored on the component follow it during the slide and after, and so
/// do step action views anchored on it. Layout and the step's camera use the moved place while the effect is on. When
/// the effect ends the component slides back to its own place. A stroke moves so the top left of its points sits at
/// <see cref="To"/>. A line has no place of its own, so a line can't be moved; move what it is anchored on instead. It
/// works on any other component without the view reacting to it.
/// </summary>
/// <remarks>
/// An app applies it from its own step action with <c>StepEffects.Applies</c>, such as a <c>"move"</c> action with a
/// component and a <c>"to"</c> place that applies <c>new MoveTo(move.To)</c>. With <c>"keep"</c> on that action the
/// component stays at the new place in later states, until a later move replaces it.
/// </remarks>
/// <param name="To">The place the component's top left corner moves to, in board units.</param>
public sealed record MoveTo(Point To) : Effect, IBoardEffect;
