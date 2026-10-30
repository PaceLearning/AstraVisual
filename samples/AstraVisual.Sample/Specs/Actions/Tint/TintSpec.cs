using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Colours some parts of a component by what they are while the state plays: calls waiting, running or returned,
/// cells compared or sorted, nodes seen or done, lines where a waiting call is paused.
/// </summary>
public sealed record TintSpec : StepActionSpec
{
    /// <summary>The id of the tree, chain, array, code, vars or calls, such as calltree.</summary>
    public required string Component { get; init; }

    /// <summary>Which parts, counting from 1 as a pick does. At least 1, at most 16.</summary>
    public required IReadOnlyList<int> Positions { get; init; }

    /// <summary>The colour the parts take, such as green.</summary>
    public required Palette Colour { get; init; }

    /// <summary>How the parts take the colour; without one, filled.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public TintLook Look { get; init; }
}
