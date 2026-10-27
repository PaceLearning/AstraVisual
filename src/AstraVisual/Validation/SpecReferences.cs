using System.Linq.Expressions;

namespace AstraVisual;

/// <summary>
/// Says which fields of a spec hold component ids, the way a validator says what the spec's rules are, so the core can
/// check that each id is on the board, and take ids out of the spec when their components are deleted.
/// </summary>
/// <typeparam name="TSpec">The spec whose fields hold component ids.</typeparam>
public abstract class SpecReferences<TSpec>
{
    private readonly List<Func<TSpec, IEnumerable<Reference>>> _fields = [];
    private readonly List<Func<TSpec, IReadOnlySet<string>, TSpec?>> _without = [];

    /// <summary>
    /// Marks a field that holds one component id, such as an arrow's <c>from</c>. When that component is deleted, the
    /// spec has nothing left to point at, so it goes too.
    /// </summary>
    protected void IdIn(Expression<Func<TSpec, string?>> field)
    {
        if (field.Body is not MemberExpression member)
            throw new ArgumentException("A reference needs to be a property of the spec, such as arrow => arrow.From.", nameof(field));

        var name = JsonPaths.Validation("", member.Member.Name);
        var get = field.Compile();

        _fields.Add(spec => get(spec) is { } id ? [new Reference(name, id)] : []);
        _without.Add((spec, ids) => get(spec) is { } id && ids.Contains(id) ? default : spec);
    }

    /// <summary>
    /// Marks a field that holds a list of component ids, such as a highlight's <c>components</c>. With
    /// <paramref name="copy"/>, which copies the spec with a new list, such as
    /// <c>(highlight, ids) =&gt; highlight with { Components = ids }</c>, deleting a component takes its id out of the
    /// list, and the spec goes only when the list is left empty; without it, the spec goes as soon as any of its
    /// components is deleted.
    /// </summary>
    protected void IdsIn(Expression<Func<TSpec, IEnumerable<string>?>> field, Func<TSpec, IReadOnlyList<string>, TSpec>? copy = null)
    {
        if (field.Body is not MemberExpression member)
            throw new ArgumentException("A reference needs to be a property of the spec, such as highlight => highlight.Components.", nameof(field));

        var name = JsonPaths.Validation("", member.Member.Name);
        var get = field.Compile();

        _fields.Add(spec => (get(spec) ?? []).Select((id, i) => new Reference($"{name}[{i}]", id)));
        _without.Add((spec, ids) =>
        {
            var all = get(spec)?.ToList() ?? [];
            IReadOnlyList<string> kept = [.. all.Where(id => !ids.Contains(id))];

            if (kept.Count == all.Count)
                return spec;

            return copy is null || kept.Count == 0 ? default : copy(spec, kept);
        });
    }

    /// <summary>Every component id in <paramref name="spec"/>, with the path to it inside the spec.</summary>
    public IReadOnlyList<Reference> Find(TSpec spec)
    {
        return [.. _fields.SelectMany(field => field(spec))];
    }

    /// <summary>
    /// <paramref name="spec"/> without the component ids in <paramref name="ids"/>: the spec itself when none of its
    /// fields name them, a copy with them taken out of its lists when every list that names them can be copied and keeps
    /// at least one id, or null when the spec has to go with them.
    /// </summary>
    public TSpec? Without(TSpec spec, IReadOnlySet<string> ids)
    {
        var kept = spec;

        foreach (var without in _without)
        {
            var next = without(kept, ids);

            if (next is null)
                return default;

            kept = next;
        }

        return kept;
    }
}
