using System.Linq.Expressions;

namespace AstraVisual;

/// <summary>
/// Says which effects a step action applies and to which components, the way <see cref="SpecReferences{TSpec}"/> says
/// which fields hold component ids.
/// </summary>
/// <typeparam name="TSpec">The step action that applies the effects.</typeparam>
public abstract class StepEffects<TSpec>
{
    private readonly List<Func<TSpec, IEnumerable<AppliedEffect>>> _effects = [];

    /// <summary>Applies the effect <paramref name="effect"/> makes to the one component in <paramref name="target"/>.</summary>
    protected void Applies(Expression<Func<TSpec, string?>> target, Func<TSpec, Effect> effect)
    {
        if (target.Body is not MemberExpression member)
            throw new ArgumentException("An effect's target needs to be a property of the step action, such as point => point.Component.", nameof(target));

        var name = JsonPaths.Validation("", member.Member.Name);
        var get = target.Compile();

        _effects.Add(spec => get(spec) is { } id ? [new AppliedEffect(name, id, effect(spec))] : []);
    }

    /// <summary>Applies the effect <paramref name="effect"/> makes to every component in <paramref name="targets"/>.</summary>
    protected void Applies(Expression<Func<TSpec, IEnumerable<string>?>> targets, Func<TSpec, Effect> effect)
    {
        if (targets.Body is not MemberExpression member)
            throw new ArgumentException("An effect's targets need to be a property of the step action, such as highlight => highlight.Components.", nameof(targets));

        var name = JsonPaths.Validation("", member.Member.Name);
        var get = targets.Compile();

        _effects.Add(spec => (get(spec) ?? []).Select((id, i) => new AppliedEffect($"{name}[{i}]", id, effect(spec))));
    }

    /// <summary>Every effect <paramref name="spec"/> applies, with the path to each target's id inside the spec.</summary>
    public IReadOnlyList<AppliedEffect> Find(TSpec spec)
    {
        return [.. _effects.SelectMany(effect => effect(spec))];
    }
}
