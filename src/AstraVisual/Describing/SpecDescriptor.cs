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

    /// <summary>What the piece is for, such as "A box for one thing, such as a server.", or null when it isn't described.</summary>
    public string? Purpose { get; private set; }

    /// <summary>One piece of this type, written into the guide as JSON, or null when there is none.</summary>
    public TSpec? ExampleSpec { get; private set; }

    /// <summary>What each described field means, by the name of its property.</summary>
    public IReadOnlyDictionary<string, string> Fields => _fields;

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

    /// <summary>Gives one piece of this type, which the guide writes as JSON so the AI sees a real one.</summary>
    protected void Example(TSpec example)
    {
        ExampleSpec = example;
    }
}
