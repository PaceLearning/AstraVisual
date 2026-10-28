namespace AstraVisual.Sample;

/// <summary>
/// Brings the atoms of a dot and cross diagram together while its state plays: they start apart with their own
/// electrons and slide back to their places, so the shared pairs form where the circles overlap.
/// </summary>
/// <param name="Seconds">How long the coming together takes.</param>
public sealed record Join(double Seconds) : Effect;
