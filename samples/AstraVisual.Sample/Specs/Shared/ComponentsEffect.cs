using System.Linq.Expressions;

namespace AstraVisual.Sample;

/// <summary>
/// The effects of a step action that applies one effect to every component in one field, such as a pulse, built from
/// that field so each such action doesn't need its own class.
/// </summary>
/// <typeparam name="TSpec">The step action.</typeparam>
public sealed class ComponentsEffect<TSpec> : StepEffects<TSpec>
{
    /// <summary>Applies the effect <paramref name="effect"/> makes to every component in <paramref name="targets"/>.</summary>
    public ComponentsEffect(Expression<Func<TSpec, IEnumerable<string>?>> targets, Func<TSpec, Effect> effect)
    {
        Applies(targets, effect);
    }
}
