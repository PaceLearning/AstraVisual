namespace AstraVisual;

/// <summary>
/// Walks every state of a board at every depth, and every step action and handler in them, each with its path in the
/// board's JSON, for the parts of the library that check or describe a whole board.
/// </summary>
internal static class StateTree
{
    /// <summary>
    /// Every state of <paramref name="board"/>, parents before their children, each with its path, such as
    /// <c>states[3].states[0]</c>, and its depth, 1 for a state in the board's own list.
    /// </summary>
    public static IReadOnlyList<(StateSpec State, string Path, int Depth)> States(BoardSpec board)
    {
        static IEnumerable<(StateSpec State, string Path, int Depth)> Each(IReadOnlyList<StateSpec> states, string path, int depth)
        {
            return states.SelectMany((state, i) => new[] { (state, $"{path}[{i}]", depth) }.Concat(Each(state.States ?? [], $"{path}[{i}].states", depth + 1)));
        }

        return [.. Each(board.States ?? [], "states", 1)];
    }

    /// <summary>
    /// Every handler of <paramref name="board"/>, the board's own first and then each state's, each with its path, such as
    /// <c>on[0]</c> or <c>states[2].on[1]</c>.
    /// </summary>
    public static IReadOnlyList<(HandlerSpec Handler, string Path)> Handlers(BoardSpec board)
    {
        return
        [
            .. (board.On ?? []).Select((handler, k) => (handler, $"on[{k}]")),
            .. States(board).SelectMany(each => (each.State.On ?? []).Select((handler, k) => (handler, $"{each.Path}.on[{k}]"))),
        ];
    }

    /// <summary>
    /// Every step action of <paramref name="board"/>, each with its path: the entry actions of every state, such as
    /// <c>states[1].actions[0]</c>, then the actions of every handler, such as <c>states[1].on[0].do[0]</c>.
    /// </summary>
    public static IReadOnlyList<(StepActionSpec Action, string Path)> Actions(BoardSpec board)
    {
        return
        [
            .. States(board).SelectMany(each => (each.State.Actions ?? []).Select((action, j) => (action, $"{each.Path}.actions[{j}]"))),
            .. Handlers(board).SelectMany(each => (each.Handler.Do ?? []).Select((action, j) => (action, $"{each.Path}.do[{j}]"))),
        ];
    }
}
