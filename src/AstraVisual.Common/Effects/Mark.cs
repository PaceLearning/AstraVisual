namespace AstraVisual.Common;

/// <summary>
/// Pins a badge on a component's top right corner while its state plays, such as a tick or a cross.
/// </summary>
/// <param name="Kind">Which badge.</param>
public sealed record Mark(MarkKind Kind) : Effect;
