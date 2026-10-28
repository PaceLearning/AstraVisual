namespace AstraVisual.Sample;

/// <summary>
/// Darkens or lightens a component's ground while its state plays, such as soot on bark or snow on a field, and lets it
/// go back to its own tone when the state ends. Only a population with a ground reacts.
/// </summary>
/// <param name="Value">How dark the ground is, from 0 the palest to 100 the darkest.</param>
public sealed record ToneTo(int Value) : Effect;
