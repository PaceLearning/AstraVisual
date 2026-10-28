using System.Text.Json.Nodes;

namespace AstraVisual.Mcp;

/// <summary>
/// Finds the states in a board's JSON by the name the tools know them by, so the state and handler tools can change a
/// state at any depth.
/// </summary>
internal static class StateNodes
{
    /// <summary>
    /// Every state in <paramref name="board"/>, at every depth, parents before the states inside them, each with the list
    /// it sits in and its place there.
    /// </summary>
    public static IReadOnlyList<StateNode> All(JsonObject board)
    {
        static IEnumerable<StateNode> Each(JsonArray list, string path)
        {
            return list.Select((node, i) => (Node: node as JsonObject, Place: i)).Where(each => each.Node is not null).SelectMany(each =>
            {
                var own = $"{path}[{each.Place}]";
                IEnumerable<StateNode> inside = each.Node!["states"] is JsonArray children ? Each(children, $"{own}.states") : [];

                return inside.Prepend(new StateNode(each.Node, list, each.Place, own));
            });
        }

        return board["states"] is JsonArray states ? [.. Each(states, "states")] : [];
    }

    /// <summary>
    /// What a tool says when <paramref name="board"/>, kept as <paramref name="id"/>, has no state called
    /// <paramref name="name"/>: the names it does have, or that it has none.
    /// </summary>
    public static string Missing(JsonObject board, string id, string name)
    {
        var names = All(board).Select(each => each.Name).ToList();

        if (names.Count == 0)
            return $"There is no state '{name}' on board '{id}', which has no states yet. Use add_state to add one.";

        return $"There is no state '{name}' on board '{id}'. Its states are: {string.Join(", ", names)}.";
    }
}

/// <summary>One state in a board's JSON, where it sits.</summary>
/// <param name="State">The state's JSON object.</param>
/// <param name="List">The list of states it sits in: the board's own, or another state's.</param>
/// <param name="Place">Its place in that list, counting from 0.</param>
/// <param name="Path">Where it is in the board's JSON, such as <c>states[1].states[0]</c>.</param>
internal sealed record StateNode(JsonObject State, JsonArray List, int Place, string Path)
{
    /// <summary>The name the tools know the state by: its id, or its <see cref="Path"/> when it has none.</summary>
    public string Name => State["id"] is JsonValue value && value.TryGetValue<string>(out var id) ? id : Path;
}
