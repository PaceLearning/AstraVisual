namespace AstraVisual;

/// <summary>
/// Marks an effect the board's canvas carries out by itself on any line, such as <see cref="Flowing"/>,
/// <see cref="Dashed"/> and <see cref="Retarget"/>. A step action may apply it to any component registered as a line, whether
/// or not the line's label view implements <see cref="IReactsToEffect{TEffect}"/> for it, and checking refuses it on a
/// component that isn't a line unless that component's view reacts to it. A label view that implements it anyway finds
/// the effect in <see cref="ComponentView{TSpec}.Effects"/> and is told when it starts, like any other effect.
/// </summary>
public interface ILineEffect;
