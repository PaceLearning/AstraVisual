namespace AstraVisual;

/// <summary>
/// A component id inside a spec, at the path where it is, such as <c>components[1]</c> inside a highlight or
/// <c>steps[0].actions[0].components[1]</c> on the board.
/// </summary>
/// <param name="Path">Where the id is, written the way the JSON is nested.</param>
/// <param name="Id">The id of the component it points at.</param>
public sealed record Reference(string Path, string Id);
