namespace AstraVisual;

/// <summary>
/// Walks the path a board takes through its states: where a jump, Next, Back and a handler's <c>go</c> lead, which
/// states a move enters, which handlers hear an event, and which actions play in each state on the path. Everything
/// here is worked out from the board and the path alone, so the player and its tests share one answer.
/// </summary>
public static class StatePath
{
    /// <summary>
    /// The path a jump to the state named <paramref name="state"/> builds: every state before it in the default order
    /// and the state itself, with no events, so a jump shows the lesson as written. Empty when the name is null or isn't
    /// on the board. A state is named the way <see cref="StateOrder"/> names it, by its id, or by its path such as
    /// <c>states[2]</c> when it has none, and a parent's name jumps to its first state, as entering it does.
    /// </summary>
    public static IReadOnlyList<Visit> Jump(BoardSpec board, string? state)
    {
        var order = StateOrder.Find(board);
        var target = state is null ? null : StateTree.States(board).Where(each => (each.State.Id ?? each.Path) == state).Select(each => each.Path).FirstOrDefault();
        var at = target is null ? -1 : order.ToList().FindIndex(each => each.Path == target || each.Path.StartsWith($"{target}.", StringComparison.Ordinal));

        return at < 0 ? [] : [.. order.Take(at + 1).Select(each => new Visit(each.Name, []))];
    }

    /// <summary>
    /// The state after the one named <paramref name="state"/> in the default order, where Next goes when no handler
    /// goes elsewhere, or null after the last state or for a name that isn't one of the states the board stops at.
    /// </summary>
    public static string? Following(BoardSpec board, string state)
    {
        var order = StateOrder.Find(board);
        var at = order.Select(each => each.Name).ToList().IndexOf(state);

        return at >= 0 && at + 1 < order.Count ? order[at + 1].Name : null;
    }

    /// <summary>
    /// Where <paramref name="path"/> leaves the board, as a player shows it: the last state's place in the default order
    /// with its title and notes, or index 0 and the board's title for an empty path, and whether the state waits.
    /// <paramref name="ended"/> is the board's own flag, since a handler's go of end may wait out its after before it
    /// stops the board, so the path alone can't tell.
    /// </summary>
    public static BoardPosition Where(BoardSpec board, IReadOnlyList<Visit> path, bool ended)
    {
        var order = StateOrder.Find(board);
        var current = path.Count == 0 ? null : StateOrder.Find(board, path[^1].State);
        var at = current is null ? -1 : order.ToList().FindIndex(each => each.Name == current.Name);

        return new BoardPosition(at + 1, order.Count, current is null ? board.Title : current.Spec.Title, current?.Spec.Notes, ended, current?.Spec.Wait == true);
    }

    /// <summary>
    /// The path after a handler's <paramref name="go"/> from the end of <paramref name="path"/>: a state id or name
    /// enters that state, or the first state inside it when it has children; <c>"next"</c> enters the following state
    /// in the default order; <c>"back"</c> drops the last state and its events. Null when the board doesn't move:
    /// <c>"end"</c>, <c>"next"</c> after the last state, <c>"back"</c> on an empty path, or a state that isn't on the
    /// board.
    /// </summary>
    public static IReadOnlyList<Visit>? Go(BoardSpec board, IReadOnlyList<Visit> path, string go)
    {
        if (go == "end")
            return null;

        if (go == "back")
            return path.Count == 0 ? null : [.. path.Take(path.Count - 1)];

        if (go == "next")
            return path.Count > 0 && Following(board, path[^1].State) is { } following ? [.. path, new Visit(following, [])] : null;

        var target = StateTree.States(board).Where(each => each.State.Id == go || each.Path == go).Select(each => each.Path).FirstOrDefault();
        var landing = target is null ? null : StateOrder.Find(board).FirstOrDefault(each => each.Path == target || each.Path.StartsWith($"{target}.", StringComparison.Ordinal));

        return landing is null ? null : [.. path, new Visit(landing.Name, [])];
    }

    /// <summary>
    /// The names of the states entered with the last state of <paramref name="path"/>, for which <see cref="Entered"/>
    /// is raised: each parent the state before on the path wasn't inside, the outermost first, then the state itself.
    /// Empty for an empty path or a state that isn't on the board.
    /// </summary>
    public static IReadOnlyList<string> Entered(BoardSpec board, IReadOnlyList<Visit> path)
    {
        var order = StateOrder.Find(board);
        var entry = path.Count == 0 ? null : order.FirstOrDefault(each => each.Name == path[^1].State);
        var previous = path.Count < 2 ? null : order.FirstOrDefault(each => each.Name == path[^2].State);

        if (entry is null)
            return [];

        return [.. entry.Parents.Where(parent => previous is null || !previous.Parents.Any(each => each.Path == parent.Path)).Select(parent => parent.Spec.Id ?? parent.Path), entry.Name];
    }

    /// <summary>
    /// Every handler heard while the state named <paramref name="state"/> is current, the nearest first: the state's
    /// own, then each parent's from the innermost out, then the board's. Only the board's for a name that isn't one of
    /// the states the board stops at.
    /// </summary>
    public static IReadOnlyList<HeardHandler> Heard(BoardSpec board, string state)
    {
        var entry = StateOrder.Find(board, state);

        return
        [
            .. entry is null ? [] : (entry.Spec.On ?? []).Select((handler, k) => new HeardHandler(handler, $"{entry.Path}.on[{k}]")),
            .. entry is null ? [] : entry.Parents.Reverse().SelectMany(parent => (parent.Spec.On ?? []).Select((handler, k) => new HeardHandler(handler, $"{parent.Path}.on[{k}]"))),
            .. (board.On ?? []).Select((handler, k) => new HeardHandler(handler, $"on[{k}]")),
        ];
    }

    /// <summary>
    /// Every action playing in the state at <paramref name="at"/> on <paramref name="path"/>: the entry actions of each
    /// parent, the outermost first, carried in when the state before on the path was already inside the parent, then
    /// the state's own, then the actions each fired handler started, each from its event's time. Empty for a state that
    /// isn't on the board.
    /// </summary>
    public static IReadOnlyList<PlayingAction> Playing(BoardSpec board, IReadOnlyList<Visit> path, int at)
    {
        var order = StateOrder.Find(board);
        var visit = path[at];
        var entry = order.FirstOrDefault(each => each.Name == visit.State);
        var previous = at == 0 ? null : order.FirstOrDefault(each => each.Name == path[at - 1].State);

        if (entry is null)
            return [];

        return
        [
            .. entry.Parents.SelectMany(parent => (parent.Spec.Actions ?? []).Select((action, j) => new PlayingAction(action, $"{parent.Path}.actions[{j}]", previous is not null && previous.Parents.Any(each => each.Path == parent.Path)))),
            .. (entry.Spec.Actions ?? []).Select((action, j) => new PlayingAction(action, $"{entry.Path}.actions[{j}]", false)),
            .. visit.Events.SelectMany(raised => raised.Fired.SelectMany(fired => (fired.Handler.Do ?? []).Select((action, j) => new PlayingAction(action, $"{fired.Path}.do[{j}]", false, raised.At)))),
        ];
    }
}
