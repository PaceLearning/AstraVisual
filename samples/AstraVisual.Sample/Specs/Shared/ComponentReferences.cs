using System.Linq.Expressions;

namespace AstraVisual.Sample;

/// <summary>
/// The references of a step action with one field holding one component id, such as the counter a count is on, built
/// from that field so each such action doesn't need its own class.
/// </summary>
/// <typeparam name="TSpec">The step action.</typeparam>
public sealed class ComponentReferences<TSpec> : SpecReferences<TSpec>
{
    /// <summary>Marks <paramref name="field"/> as holding a component id.</summary>
    public ComponentReferences(Expression<Func<TSpec, string?>> field)
    {
        IdIn(field);
    }
}
