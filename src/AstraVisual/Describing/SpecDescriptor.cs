using System.Linq.Expressions;

namespace AstraVisual;

/// <summary>
/// Says what a piece is for, what each of its fields means and what one looks like, the way <see cref="SpecReferences{TSpec}"/>
/// says which fields hold ids, so the AI can read how to write it. Each field's name in JSON, its type and whether it is
/// required come from the piece's JSON information; the descriptor only adds what they mean.
/// </summary>
/// <typeparam name="TSpec">The piece being described.</typeparam>
public abstract class SpecDescriptor<TSpec>
{
    private readonly Dictionary<string, string> _fields = new(StringComparer.Ordinal);
    private readonly Dictionary<Type, Dictionary<string, string>> _nested = [];

    /// <summary>What the piece is for, such as "A box for one thing, such as a server.", or null when it isn't described.</summary>
    public string? Purpose { get; private set; }

    /// <summary>One piece of this type, written into the guide as JSON, or null when there is none.</summary>
    public TSpec? ExampleSpec { get; private set; }

    /// <summary>What each described field means, by the name of its property.</summary>
    public IReadOnlyDictionary<string, string> Fields => _fields;

    /// <summary>
    /// What each described field of a nested record means, by the record's type and then the name of its property, as
    /// given with <see cref="For{TItem}"/>.
    /// </summary>
    public IReadOnlyDictionary<Type, IReadOnlyDictionary<string, string>> NestedFields => _nested.ToDictionary(each => each.Key, each => (IReadOnlyDictionary<string, string>)each.Value);

    /// <summary>
    /// What the property named <paramref name="property"/> of <paramref name="shape"/> means, where the shape is the piece
    /// itself or a record nested in it, or null when it isn't described.
    /// </summary>
    public string? Meaning(Type shape, string property)
    {
        if (shape == typeof(TSpec) && _fields.TryGetValue(property, out var own))
            return own;

        return _nested.GetValueOrDefault(shape)?.GetValueOrDefault(property);
    }

    /// <summary>Says what the piece is for.</summary>
    protected void Describe(string purpose)
    {
        Purpose = purpose;
    }

    /// <summary>Says what a field means, such as <c>Field(card => card.Label, "The name on the card. At most 30 characters.")</c>.</summary>
    protected void Field<TValue>(Expression<Func<TSpec, TValue>> field, string meaning)
    {
        if (field.Body is not MemberExpression member)
            throw new ArgumentException("A described field needs to be a property of the spec, such as card => card.Label.", nameof(field));

        _fields[member.Member.Name] = meaning;
    }

    /// <summary>
    /// Starts describing the fields of a record nested in the piece, such as each channel in a list of channels:
    /// <c>For&lt;MembraneChannel&gt;().Field(channel =&gt; channel.Name, "The channel's name. At most 20 characters.")</c>.
    /// The guide writes that text under the nested record's own fields, wherever the piece holds one, alone, in a list or
    /// as the values of an object.
    /// </summary>
    /// <typeparam name="TItem">The nested record being described.</typeparam>
    protected NestedDescriptor<TItem> For<TItem>()
    {
        if (!_nested.TryGetValue(typeof(TItem), out var fields))
            _nested[typeof(TItem)] = fields = new(StringComparer.Ordinal);

        return new NestedDescriptor<TItem>(fields);
    }

    /// <summary>Gives one piece of this type, which the guide writes as JSON so the AI sees a real one.</summary>
    protected void Example(TSpec example)
    {
        ExampleSpec = example;
    }
}

/// <summary>
/// Says what the fields of a record nested in a piece mean, from <see cref="SpecDescriptor{TSpec}.For{TItem}"/>, so the
/// guide can explain each field of a list item or a nested object the way it explains the piece's own fields.
/// </summary>
/// <typeparam name="TItem">The nested record being described.</typeparam>
public sealed class NestedDescriptor<TItem>
{
    private readonly Dictionary<string, string> _fields;

    internal NestedDescriptor(Dictionary<string, string> fields)
    {
        _fields = fields;
    }

    /// <summary>
    /// Says what a field of the nested record means, such as <c>Field(channel =&gt; channel.Open, "Whether the channel lets
    /// ions through.")</c>, and gives this back so several fields can be described in a row.
    /// </summary>
    public NestedDescriptor<TItem> Field<TValue>(Expression<Func<TItem, TValue>> field, string meaning)
    {
        if (field.Body is not MemberExpression member)
            throw new ArgumentException("A described field needs to be a property of the record, such as channel => channel.Name.", nameof(field));

        _fields[member.Member.Name] = meaning;

        return this;
    }
}
