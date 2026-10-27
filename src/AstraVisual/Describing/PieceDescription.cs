using System.Text.Json;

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
public sealed record FieldDescription(string Name, Type Type, bool Required, string? Meaning);
