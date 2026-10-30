namespace AstraVisual.Common;

/// <summary>
/// Surrounds a component with a soft glow in a colour while its state plays.
/// </summary>
/// <param name="Colour">The colour of the glow.</param>
public sealed record Glow(Palette Colour) : Effect;
