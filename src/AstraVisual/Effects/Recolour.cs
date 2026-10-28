namespace AstraVisual;

/// <summary>
/// Draws a component in <see cref="Colour"/> instead of its own colour while its state plays: the canvas outline of a
/// box, the line itself and its heads, or a stroke's ink. When the effect ends the component is drawn in its own colour
/// again. A component the board draws no outline for, whose view draws everything, shows no change unless its view
/// reacts to it. It works on any other component without the view reacting to it.
/// </summary>
/// <remarks>
/// An app applies it from its own step action with <c>StepEffects.Applies</c>, such as a <c>"colour"</c> action with
/// components and a colour that applies <c>new Recolour(colour.Colour)</c>, to turn a wrong answer's border red.
/// </remarks>
/// <param name="Colour">The colour the component is drawn in while the effect is on.</param>
public sealed record Recolour(Palette Colour) : Effect, IBoardEffect;
