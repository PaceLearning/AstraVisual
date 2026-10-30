using System.Linq.Expressions;

namespace AstraVisual.Common;

/// <summary>
/// The references of a step action with one field of component ids, such as the components a pulse is on, built from
/// that field so each such action doesn't need its own class.
/// </summary>
/// <typeparam name="TSpec">The step action.</typeparam>
public sealed class ComponentsReferences<TSpec> : SpecReferences<TSpec>
{
    /// <summary>Marks <paramref name="field"/> as holding component ids, with <paramref name="copy"/> copying the action with fewer.</summary>
    public ComponentsReferences(Expression<Func<TSpec, IEnumerable<string>?>> field, Func<TSpec, IReadOnlyList<string>, TSpec> copy)
    {
        IdsIn(field, copy);
    }
}
