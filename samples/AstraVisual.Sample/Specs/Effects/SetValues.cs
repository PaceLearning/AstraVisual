namespace AstraVisual.Sample;

/// <summary>
/// Gives some parts of a component new values while its state plays: variables by name, cells of an array or nodes of a
/// chain by the index shown under them, nodes of a tree by their level order position. A view merges every set on it
/// in order over the values its spec gives, and a key the component doesn't have is ignored.
/// </summary>
/// <param name="Values">The new values by key.</param>
public sealed record SetValues(IReadOnlyDictionary<string, string> Values) : Effect;
