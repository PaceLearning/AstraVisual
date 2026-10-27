using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace AstraVisual;

/// <summary>
/// What the AI reads about one registered piece, a component or a step action: its name in JSON, what it is for, its own
/// fields and an example.
/// </summary>
/// <param name="Name">The piece's name in JSON, its <c>"type"</c> or <c>"do"</c>.</param>
/// <param name="Purpose">What the piece is for, or null when it isn't described.</param>
/// <param name="Fields">The piece's own fields, leaving out the ones every component has.</param>
/// <param name="Example">One piece of this type as JSON, without its name, or null when there is none.</param>
public sealed record PieceDescription(string Name, string? Purpose, IReadOnlyList<FieldDescription> Fields, JsonElement? Example)
{
    /// <summary>
    /// Whether a component of this type says which parts it has, so part anchors such as <c>"search#4"</c> are checked
    /// against them.
    /// </summary>
    public bool HasParts { get; init; }

    /// <summary>The names of the parts of the example, in order, or null when the type has no parts or no example.</summary>
    public IReadOnlyList<string>? ExampleParts { get; init; }
}

/// <summary>One field of a piece, as the AI reads it.</summary>
/// <param name="Name">The field's name in JSON, such as <c>label</c>.</param>
/// <param name="Type">The field's type in C#, which the guide turns into words, such as text or a place.</param>
/// <param name="Required">Whether every piece of this type has to give the field.</param>
/// <param name="Meaning">What the field means, or null when it isn't described.</param>
public sealed record FieldDescription(string Name, Type Type, bool Required, string? Meaning)
{
    // How many records deep the guide explains nested fields, so the guide stays short however deep records go.
    private const int Depth = 4;

    /// <summary>
    /// The fields of the record the field holds, alone, as each item of a list or as each value of an object, or null
    /// when it holds no record, such as text, a number or a place, when it holds a record it is already inside, or when
    /// the record is nested too deep to explain.
    /// </summary>
    public IReadOnlyList<FieldDescription>? Fields { get; init; }

    /// <summary>
    /// The JSON name of the field above this one whose record this field holds again, such as <c>root</c> for the
    /// <c>children</c> of a folder that holds folders, or an empty name when it holds the piece itself, so the guide can
    /// say it has the same fields instead of listing them forever; null when the field doesn't hold a record it is
    /// already inside.
    /// </summary>
    public string? Repeats { get; init; }

    /// <summary>
    /// Describes the fields in <paramref name="properties"/> of the record <paramref name="shape"/>, taking what each
    /// means from <paramref name="meaning"/> by the record's type and the property's name, and the fields of every record
    /// they hold in turn, up to a few records deep.
    /// </summary>
    internal static IReadOnlyList<FieldDescription> Describe(Type shape, IEnumerable<JsonPropertyInfo> properties, Func<Type, string, string?> meaning)
    {
        static IReadOnlyList<FieldDescription> Each(Type shape, IEnumerable<JsonPropertyInfo> properties, Func<Type, string, string?> meaning, IReadOnlyList<(Type Shape, string Field)> path)
        {
            return [.. properties.Select(property =>
            {
                var described = property.AttributeProvider is MemberInfo member ? meaning(shape, member.Name) : null;
                var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                var info = property.Options.TryGetTypeInfo(type, out var found) ? found : null;

                // A list or an object of values is explained by what each item or value is.
                while (info is { Kind: JsonTypeInfoKind.Enumerable or JsonTypeInfoKind.Dictionary, ElementType: { } element })
                    info = property.Options.TryGetTypeInfo(Nullable.GetUnderlyingType(element) ?? element, out var inner) ? inner : null;

                // The board's own shapes, such as a place or a size, are said in words of their own.
                var record = info is { Kind: JsonTypeInfoKind.Object, Properties.Count: > 0 } && info.Type != typeof(Point) && info.Type != typeof(Size) && info.Type != typeof(StrokePoint) ? info : null;
                var repeats = record is null ? null : path.Where(step => step.Shape == record.Type).Select(step => step.Field).FirstOrDefault();
                var nested = record is not null && repeats is null && path.Count < Depth;

                return new FieldDescription(property.Name, property.PropertyType, property.IsRequired, described) { Fields = nested ? Each(record!.Type, record.Properties, meaning, [.. path, (record.Type, property.Name)]) : null, Repeats = repeats };
            })];
        }

        return Each(shape, properties, meaning, [(shape, "")]);
    }
}
