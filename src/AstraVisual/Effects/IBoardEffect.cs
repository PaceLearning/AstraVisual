namespace AstraVisual;

/// <summary>
/// Marks an effect the board carries out by itself on any component, such as <see cref="Hidden"/> and
/// <see cref="MoveTo"/>. A step action may apply it to a component whose view doesn't implement
/// <see cref="IReactsToEffect{TEffect}"/> for it, or that has no view at all, like a line or a stroke, and the board
/// still checks. A view that implements it anyway finds the effect in <see cref="ComponentView{TSpec}.Effects"/> and is
/// told when it starts, like any other effect.
/// </summary>
public interface IBoardEffect;
