namespace AstraVisual;

/// <summary>
/// Takes a component off the board while its state plays. The board doesn't render its view, the canvas doesn't draw its
/// outline or its stroke, lines anchored on it aren't drawn, step action views anchored on it don't show, and the camera
/// leaves it out when it frames the state. The component keeps its place in the layout, so nothing moves when it shows
/// again. It works on any component, a line or a stroke too, without the view reacting to it.
/// </summary>
/// <remarks>
/// An app applies it from its own step action with <c>StepEffects.Applies</c>, such as a <c>"hide"</c> action that
/// applies <c>new Hidden()</c> to its components. With <c>"keep"</c> on that action the component stays hidden in later
/// states, and a <c>"show"</c> action that applies <c>new Hidden(false)</c> replaces the kept effect, so the component
/// appears partway through a lesson and stays.
/// </remarks>
/// <param name="Hides">
/// Whether the component is hidden. False shows it, which is only useful to end a <see cref="Hidden"/> kept from an
/// earlier state, since a later effect of the same type on the same component replaces a kept one.
/// </param>
public sealed record Hidden(bool Hides = true) : Effect, IBoardEffect;
