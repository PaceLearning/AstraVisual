using System.Linq.Expressions;

namespace AstraVisual;

/// <summary>
/// Says which fields of a spec hold component ids, the way a validator says what the spec's rules are, so the core can
/// check that each id is on the board.
/// </summary>
/// <typeparam name="TSpec">The spec whose fields hold component ids.</typeparam>
public abstract class SpecReferences<TSpec>
{
    private readonly List<Func<TSpec, IEnumerable<Reference>>> _fields = [];

    /// <summary>Marks a field that holds one component id, such as an arrow's <c>from</c>.</summary>
    protected void IdIn(Expression<Func<TSpec, string?>> field)
    {
        if (field.Body is not MemberExpression member)
            throw new ArgumentException("A reference needs to be a property of the spec, such as arrow => arrow.From.", nameof(field));

        var name = JsonPaths.Validation("", member.Member.Name);
        var get = field.Compile();

        _fields.Add(spec => get(spec) is { } id ? [new Reference(name, id)] : []);
    }

    /// <summary>Marks a field that holds a list of component ids, such as a highlight's <c>components</c>.</summary>
    protected void IdsIn(Expression<Func<TSpec, IEnumerable<string>?>> field)
    {
        if (field.Body is not MemberExpression member)
            throw new ArgumentException("A reference needs to be a property of the spec, such as highlight => highlight.Components.", nameof(field));

        var name = JsonPaths.Validation("", member.Member.Name);
        var get = field.Compile();

        _fields.Add(spec => (get(spec) ?? []).Select((id, i) => new Reference($"{name}[{i}]", id)));
    }

    /// <summary>Every component id in <paramref name="spec"/>, with the path to it inside the spec.</summary>
    public IReadOnlyList<Reference> Find(TSpec spec)
    {
        return [.. _fields.SelectMany(field => field(spec))];
    }
}
