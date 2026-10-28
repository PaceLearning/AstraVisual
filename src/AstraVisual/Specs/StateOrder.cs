namespace AstraVisual;

/// <summary>
/// Finds the default order of a board's states: the order Next plays them in when no handler goes elsewhere, which is
/// also the order a jump replays to reach a state, so a jump shows the lesson as written.
/// </summary>
public static class StateOrder
{
    /// <summary>
    /// The states <paramref name="board"/> can stop at, in the default order: depth first, each state's children in place
    /// of it, since a parent is never current on its own. A state with an empty list of children is one the board stops at.
    /// </summary>
    public static IReadOnlyList<OrderedState> Find(BoardSpec board)
    {
        // A parent is entered with a state only when the state is its first; a later child finds every parent already
        // entered.
        static IEnumerable<OrderedState> Each(IReadOnlyList<StateSpec> states, string path, IReadOnlyList<ParentState> parents)
        {
            return states.SelectMany((state, i) =>
            {
                var own = $"{path}[{i}]";
                IReadOnlyList<ParentState> above = i == 0 ? parents : [.. parents.Select(parent => parent with { EnteredHere = false })];

                return state.States is { Count: > 0 } children ? Each(children, $"{own}.states", [.. above, new ParentState(state, own, true)]) : [new OrderedState(state, own, above)];
            });
        }

        return [.. Each(board.States ?? [], "states", [])];
    }

    /// <summary>
    /// The state of <paramref name="board"/> the board can stop at whose <see cref="OrderedState.Name"/> is
    /// <paramref name="name"/>, or null when there is none, such as for a parent, which is never current on its own.
    /// </summary>
    public static OrderedState? Find(BoardSpec board, string name)
    {
        return Find(board).FirstOrDefault(state => state.Name == name);
    }
}

/// <summary>
/// One state a board can stop at, in its place in the default order, with the parents it sits in.
/// </summary>
/// <param name="Spec">The state.</param>
/// <param name="Path">Where the state is in the board's JSON, such as <c>states[3].states[0]</c>.</param>
/// <param name="Parents">The states it sits in, the outermost first.</param>
public sealed record OrderedState(StateSpec Spec, string Path, IReadOnlyList<ParentState> Parents)
{
    /// <summary>
    /// The name the board, its tools and its messages know the state by: its id, or its <see cref="Path"/> when it has
    /// none.
    /// </summary>
    public string Name => Spec.Id ?? Path;

    /// <summary>
    /// The state whose camera frames this one: the state itself when it has a camera, otherwise the nearest parent with
    /// one, otherwise the state itself, whose empty camera frames the whole board.
    /// </summary>
    public StateSpec Framing => new[] { Spec }.Concat(Parents.Reverse().Select(parent => parent.Spec)).FirstOrDefault(state => state.Camera is { Count: > 0 } || state.CameraAreas is { Count: > 0 }) ?? Spec;

    /// <summary>
    /// Every action playing while the state is current: each parent's entry actions, the outermost first, then the
    /// state's own, each with its path on the board.
    /// </summary>
    public IReadOnlyList<PlayingAction> Actions =>
    [
        .. Parents.SelectMany(parent => (parent.Spec.Actions ?? []).Select((action, j) => new PlayingAction(action, $"{parent.Path}.actions[{j}]", !parent.EnteredHere))),
        .. (Spec.Actions ?? []).Select((action, j) => new PlayingAction(action, $"{Path}.actions[{j}]", false)),
    ];
}

/// <summary>
/// One parent of a state the board can stop at.
/// </summary>
/// <param name="Spec">The parent state.</param>
/// <param name="Path">Where the parent is in the board's JSON, such as <c>states[3]</c>.</param>
/// <param name="EnteredHere">
/// Whether the parent is entered along with the state, because the state is its first, rather than before it.
/// </param>
public sealed record ParentState(StateSpec Spec, string Path, bool EnteredHere);

/// <summary>
/// One action playing while a state is current: its own, one of a parent's, or one a handler started.
/// </summary>
/// <param name="Action">The action.</param>
/// <param name="Path">
/// Where the action is in the board's JSON, such as <c>states[3].actions[1]</c> or <c>states[3].on[0].do[1]</c>.
/// </param>
/// <param name="Carried">
/// Whether it belongs to a parent entered before the state, so it started earlier and plays from the state's start.
/// </param>
/// <param name="Since">
/// How long after the state was entered whatever started the action happened, in milliseconds: 0 for an entry action,
/// or the time of the event whose handler started it.
/// </param>
public sealed record PlayingAction(StepActionSpec Action, string Path, bool Carried, int Since = 0)
{
    /// <summary>
    /// How long after the state is entered the action begins, in milliseconds: its <c>after</c> counted from
    /// <see cref="Since"/>, or 0 when it was carried in from a parent entered earlier.
    /// </summary>
    public int Starts => Carried ? 0 : Since + (Action.After ?? 0);
}
