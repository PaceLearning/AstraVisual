namespace AstraVisual;

/// <summary>
/// Deletes components from a board along with everything that only made sense with them: lines anchored on them, and
/// step actions left pointing at nothing. Steps themselves always stay.
/// </summary>
/// <remarks>Builds the deleter from the catalogs that know which fields of each piece hold component ids.</remarks>
public sealed class BoardDeleter(ComponentCatalog componentsCatalog, StepActionCatalog stepActionsCatalog)
{
    /// <summary>
    /// A copy of <paramref name="board"/> without the components in <paramref name="ids"/>. A component or step action
    /// that points at a deleted component loses that id, or is deleted too when it can't do without it, such as an arrow
    /// from it; and each step's camera loses the deleted ids and the parts of deleted components, framing the whole board
    /// once neither ids nor rectangles are left. The board
    /// given is left as it is.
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

        IReadOnlyList<StepSpec>? steps = board.Steps?.Select(step =>
        {
            IReadOnlyList<string>? camera = step.Camera?.Where(id => !deleted.Contains(Anchor.OnComponent.Parse(id).Id)).ToList();
            IReadOnlyList<StepActionSpec>? actions = step.Actions?
                .Select(action => stepActionsCatalog.Find(action) is { } registration ? registration.Without(action, deleted) : action)
                .OfType<StepActionSpec>()
                .ToList();

            return step with { Camera = camera is { Count: > 0 } ? camera : null, Actions = actions };
        }).ToList();

        return board with { Components = components, Steps = steps };
    }
}
