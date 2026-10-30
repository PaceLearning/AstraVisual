namespace AstraVisual.Common;

/// <summary>
/// Colours some parts of a component by what they are while its state plays, counting from 1 as a pick does: a call
/// waiting, a call that returned, work that was wasted. A view gathers every tint on it, the later one winning on a
/// part tinted twice.
/// </summary>
/// <param name="Positions">Which parts, counting from 1.</param>
/// <param name="Colour">The colour the parts take.</param>
/// <param name="Look">How the parts take the colour: filled, ringed or faint.</param>
public sealed record Tinted(IReadOnlyList<int> Positions, Palette Colour, TintLook Look) : Effect;
