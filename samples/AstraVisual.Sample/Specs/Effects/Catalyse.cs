namespace AstraVisual.Sample;

/// <summary>
/// Lowers the activation energy of a reaction profile while its state plays: a second path with a lower hump draws
/// itself and the Ea arrow shrinks to it, while the energy change stays as it was.
/// </summary>
/// <param name="To">The new barrier as a percent of the original, from 10 to 90.</param>
public sealed record Catalyse(int To) : Effect;
