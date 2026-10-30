using System.Linq.Expressions;

namespace AstraVisual.Common;

/// <summary>
/// The effects of a step action that applies one effect to the one component in one field, such as a count on a
/// counter, built from that field so each such action doesn't need its own class.
/// </summary>
/// <typeparam name="TSpec">The step action.</typeparam>
public sealed class ComponentEffect<TSpec> : StepEffects<TSpec>
{
    /// <summary>Applies the effect <paramref name="effect"/> makes to the component in <paramref name="target"/>.</summary>
    public ComponentEffect(Expression<Func<TSpec, string?>> target, Func<TSpec, Effect> effect)
    {
        Applies(target, effect);
    }
}
