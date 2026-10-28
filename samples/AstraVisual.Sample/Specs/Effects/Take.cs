namespace AstraVisual.Sample;

/// <summary>
/// Takes electrons into an atom's outer shell while its state plays: they slide in from the giving atom's side after
/// the giving atom has let them go, drawn with the other mark, and the charge badge changes once they have landed.
/// The atom keeps the result after the state.
/// </summary>
/// <param name="Electrons">How many electrons arrive, from 1 to 3.</param>
/// <param name="Side">The side of the giving atom this atom is on, so the electrons arrive from the opposite one.</param>
public sealed record Take(int Electrons, TransferSide Side) : Effect;
