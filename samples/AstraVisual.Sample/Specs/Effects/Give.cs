namespace AstraVisual.Sample;

/// <summary>
/// Gives away an atom's outer electrons while its state plays: they slide off toward the atom that takes them and
/// fade, and the charge badge changes once they have landed. The atom keeps the result after the state.
/// </summary>
/// <param name="Electrons">How many electrons leave, from 1 to 3.</param>
/// <param name="Side">The side of this atom the taking atom is on, which the electrons leave toward.</param>
public sealed record Give(int Electrons, TransferSide Side) : Effect;
