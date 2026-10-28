namespace AstraVisual;

/// <summary>
/// Deletes components from a board along with everything that only made sense with them: lines anchored on them, and
/// step actions and handlers left pointing at nothing. States themselves always stay.
/// </summary>
/// <remarks>Builds the deleter from the catalogs that know which fields of each piece hold component ids.</remarks>
public sealed class BoardDeleter(ComponentCatalog componentsCatalog, StepActionCatalog stepActionsCatalog)
{
    /// <summary>
    /// A copy of <paramref name="board"/> without the components in <paramref name="ids"/>. A component or step action
    /// that points at a deleted component loses that id, or is deleted too when it can't do without it, such as an
    /// arrow from it, whether the action is a state's or a handler's; a handler whose <c>from</c> is a deleted component
    /// or one of its parts is deleted, and so is a handler left with no actions and no go; and each state's camera, at every depth, loses the deleted ids and the parts of
    /// deleted components, framing the whole board once neither ids nor rectangles are left. The board given is left as
    /// it is.
    /// </summary>
    public BoardSpec Delete(BoardSpec board, IEnumerable<string> ids)
    {
        var deleted = ids.ToHashSet(StringComparer.Ordinal);
        var components = board.Components;
        var count = 0;

        // A component deleted because of another can itself be pointed at, such as a highlight on an arrow whose card
        // went, so this goes round until nothing more is deleted.
        do
        {
            count = deleted.Count;

            var kept = components
                .Where(component => !deleted.Contains(component.Id))
                .Select(component => (component.Id, Spec: componentsCatalog.Find(component) is { } registration ? registration.Without(component, deleted) : component))
                .ToList();

            deleted.UnionWith(kept.Where(each => each.Spec is null).Select(each => each.Id));
            components = [.. kept.Select(each => each.Spec).OfType<ComponentSpec>()];
        }
        while (deleted.Count > count);

        Func<IReadOnlyList<StepActionSpec>?, IReadOnlyList<StepActionSpec>?> without = actions => actions?
            .Select(action => stepActionsCatalog.Find(action) is { } registration ? registration.Without(action, deleted) : action)
            .OfType<StepActionSpec>()
            .ToList();
        // A handler listening to a deleted component, or a part of one, can never hear anything, so it goes too, and so
        // does one whose actions all went with the components, when it has no go to do instead.
        Func<IReadOnlyList<HandlerSpec>?, IReadOnlyList<HandlerSpec>?> heard = handlers => handlers?
            .Where(handler => handler.From is not { } from || !deleted.Contains(Anchor.OnComponent.Parse(from).Id))
            .Select(handler => handler with { Do = without(handler.Do) is { Count: > 0 } left ? left : null })
            .Where(handler => handler.Do is not null || handler.Go is not null)
            .ToList();

        IReadOnlyList<StateSpec>? Kept(IReadOnlyList<StateSpec>? states)
        {
            return states?.Select(state =>
            {
                IReadOnlyList<string>? camera = state.Camera?.Where(id => !deleted.Contains(Anchor.OnComponent.Parse(id).Id)).ToList();

                return state with { Camera = camera is { Count: > 0 } ? camera : null, Actions = without(state.Actions), On = heard(state.On), States = Kept(state.States) };
            }).ToList();
        }

        return board with { Components = components, States = Kept(board.States), On = heard(board.On) };
    }
}
