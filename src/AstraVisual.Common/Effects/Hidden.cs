namespace AstraVisual.Common;

/// <summary>
/// Hides a component's words while its state plays, for something that isn't there yet or is already gone. The outline
/// the board draws stays, so it suits components without an outline.
/// </summary>
public sealed record Hidden : Effect;
