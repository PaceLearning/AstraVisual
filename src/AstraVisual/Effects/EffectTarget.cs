namespace AstraVisual;

/// <summary>
/// The component an effect lands on, as an effect's own check sees it: its spec, the name its type is registered as, and
/// its parts when its type says which it has.
/// </summary>
/// <param name="Spec">The spec of the component the effect lands on.</param>
/// <param name="Type">The name the component's type is registered as, such as <c>counter</c>.</param>
/// <param name="Parts">The names of the component's parts in order, or null when its type doesn't say which it has.</param>
public sealed record EffectTarget(ComponentSpec Spec, string Type, IReadOnlyList<string>? Parts);
