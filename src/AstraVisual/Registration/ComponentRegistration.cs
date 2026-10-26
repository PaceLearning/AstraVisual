using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FluentValidation;

namespace AstraVisual;

/// <summary>
/// One type of component an app has registered, found from JSON by its <see cref="Name"/>.
/// </summary>
public abstract record ComponentRegistration
{
    /// <summary>The component's name in JSON, the word after <c>"type"</c>, such as <c>"card"</c>.</summary>
    public required string Name { get; init; }

    /// <summary>The record the component's JSON is read into.</summary>
    public abstract Type Spec { get; }

    /// <summary>
    /// The <see cref="ComponentView{TSpec}"/> that draws the component's words; without one, the component is checked but
    /// not drawn. The annotation keeps the whole view when the app is trimmed, which is what Blazor asks of any component
    /// it builds from a type.
    /// </summary>
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public Type? View { get; init; }

    /// <summary>The size the component takes on the board when it gives none.</summary>
    public Size? DefaultSize { get; init; }

    /// <summary>The shape the board sketches under the component's view.</summary>
    public Outline Outline { get; init; } = Outline.Rectangle;

    /// <summary>Reads <paramref name="json"/> into this type's record, or gives back what is wrong at <paramref name="path"/>.</summary>
    public abstract ReadResult<ComponentSpec> Read(JsonElement json, string path);

    /// <summary>Checks <paramref name="spec"/> against this type's own rules, giving back what is wrong at <paramref name="path"/>.</summary>
    public abstract IReadOnlyList<Problem> Validate(ComponentSpec spec, string path);

    /// <summary>Every component id <paramref name="spec"/> points at, at its path inside <paramref name="path"/>.</summary>
    public abstract IReadOnlyList<Reference> FindReferences(ComponentSpec spec, string path);
}

/// <summary>
/// The registration of one type of component, which knows the record its JSON is read into.
/// </summary>
/// <typeparam name="TSpec">The record the component's JSON is read into.</typeparam>
public sealed record ComponentRegistration<TSpec> : ComponentRegistration where TSpec : ComponentSpec
{
    /// <summary>The source generated JSON information that reads and writes <typeparamref name="TSpec"/>.</summary>
    public required JsonTypeInfo<TSpec> Json { get; init; }

    /// <summary>The component's own rules, such as how long a label may be; without one, nothing beyond reading is checked.</summary>
    public IValidator<TSpec>? Validator { get; init; }

    /// <summary>The fields that hold component ids, such as an arrow's <c>from</c>; without them, the component points at nothing.</summary>
    public SpecReferences<TSpec>? References { get; init; }

    /// <inheritdoc/>
    public override Type Spec => typeof(TSpec);

    /// <inheritdoc/>
    public override ReadResult<ComponentSpec> Read(JsonElement json, string path)
    {
        try
        {
            return json.Deserialize(Json)!;
        }
        catch (JsonException exception)
        {
            return ReadResult<ComponentSpec>.Fail(JsonPaths.Join(path, exception.Path), exception.Message);
        }
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Problem> Validate(ComponentSpec spec, string path)
    {
        if (Validator is null || spec is not TSpec typed)
            return [];

        return [.. Validator.Validate(typed).Errors.Select(failure => new Problem(JsonPaths.Validation(path, failure.PropertyName), failure.ErrorMessage))];
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Reference> FindReferences(ComponentSpec spec, string path)
    {
        if (References is null || spec is not TSpec typed)
            return [];

        return [.. References.Find(typed).Select(reference => reference with { Path = JsonPaths.Property(path, reference.Path) })];
    }
}
