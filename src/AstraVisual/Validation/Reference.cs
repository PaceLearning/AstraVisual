namespace AstraVisual;

/// <summary>
/// A component id inside a spec, at the path where it is, such as <c>components[1]</c> inside a highlight or
/// <c>states[0].actions[0].components[1]</c> on the board, with the part of the component it names when it is written as
/// a part anchor, such as <c>"cell#nucleus"</c>.
/// </summary>
/// <param name="Path">Where the id is, written the way the JSON is nested.</param>
/// <param name="Id">The id of the component it points at.</param>
/// <param name="Part">The part of that component it names, a name or a position counting from 1, or null for the whole component.</param>
public sealed record Reference(string Path, string Id, string? Part = null);
