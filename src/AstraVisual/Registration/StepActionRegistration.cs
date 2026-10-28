using System.Reflection;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FluentValidation;

namespace AstraVisual;

/// <summary>
/// One type of step action an app has registered, found from JSON by its <see cref="Name"/>.
/// </summary>
public abstract record StepActionRegistration
{
    /// <summary>The action's name in JSON, the word after <c>"do"</c>, such as <c>"highlight"</c>.</summary>
    public required string Name { get; init; }

    /// <summary>The record the action's JSON is read into.</summary>
    public abstract Type Spec { get; }

    /// <summary>
    /// The <see cref="StepActionView{TSpec}"/> that draws the action while its step plays; without one, the action only
    /// applies effects. The annotation keeps the whole view when the app is trimmed, which is what Blazor asks of any
    /// component it builds from a type.
    /// </summary>
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public Type? View { get; init; }

    /// <summary>
    /// The most the action's view grows to, in board units: it takes the width its content needs up to this width, and as
    /// many lines as its content needs.
    /// </summary>
    public Size? DefaultSize { get; init; }

    /// <summary>
    /// The side of a component the action's view goes on unless the action's own <c>"side"</c> says otherwise, or null
    /// when its view isn't placed beside a component.
    /// </summary>
    public virtual Side? DefaultSide => null;

    /// <summary>
    /// The events the action's view raises, such as an app's answered event from a question, so the guide can list them
    /// under the action and the board check can refuse a handler that listens to the action for an event it never raises.
    /// </summary>
    public IReadOnlyList<Type> Raises { get; init; } = [];

    /// <summary>
    /// Whether the action's view tells the board when it has finished, such as when its animation ends or its question is
    /// answered, so the board raises <see cref="Done"/> then; without it, the board raises <see cref="Done"/> as soon as the
    /// action starts, so a chain of actions never hangs.
    /// </summary>
    public bool ReportsDone { get; init; }

    /// <summary>Reads <paramref name="json"/> into this type's record, or gives back what is wrong at <paramref name="path"/>.</summary>
    public abstract ReadResult<StepActionSpec> Read(JsonElement json, string path);

    /// <summary>
    /// Writes <paramref name="spec"/> as the JSON <see cref="Read"/> reads, without its name in JSON, or null when it isn't
    /// of this registration's type.
    /// </summary>
    public abstract JsonElement? Write(StepActionSpec spec);

    /// <summary>What the AI reads about this piece: its name, what it is for, its own fields and an example.</summary>
    public abstract PieceDescription Describe();

    /// <summary>Checks <paramref name="spec"/> against this type's own rules, giving back what is wrong at <paramref name="path"/>.</summary>
    public abstract IReadOnlyList<Problem> Validate(StepActionSpec spec, string path);

    /// <summary>
    /// Every component id <paramref name="spec"/> points at, at its path inside <paramref name="path"/>: the fields it
    /// marked as references, and the component its view is anchored on.
    /// </summary>
    public abstract IReadOnlyList<Reference> FindReferences(StepActionSpec spec, string path);

    /// <summary>Every effect <paramref name="spec"/> applies, with each target's path inside <paramref name="path"/>.</summary>
    public abstract IReadOnlyList<AppliedEffect> FindEffects(StepActionSpec spec, string path);

    /// <summary>Where <paramref name="spec"/>'s view goes, or null when it has no place or its anchor is missing.</summary>
    public abstract Place? FindPlace(StepActionSpec spec);

    /// <summary>
    /// <paramref name="spec"/> without the deleted components in <paramref name="ids"/>: the action itself when it doesn't
    /// point at them, a copy with them taken out of its lists, or null when it has to be deleted too, such as a popup
    /// anchored on one of them.
    /// </summary>
    public abstract StepActionSpec? Without(StepActionSpec spec, IReadOnlySet<string> ids);
}

/// <summary>
/// The registration of one type of step action, which knows the record its JSON is read into.
/// </summary>
/// <typeparam name="TSpec">The record the action's JSON is read into.</typeparam>
public sealed record StepActionRegistration<TSpec> : StepActionRegistration where TSpec : StepActionSpec
{
    /// <summary>The source generated JSON information that reads and writes <typeparamref name="TSpec"/>.</summary>
    public required JsonTypeInfo<TSpec> Json { get; init; }

    /// <summary>The action's own rules, such as needing at least one component; without one, nothing beyond reading is checked.</summary>
    public IValidator<TSpec>? Validator { get; init; }

    /// <summary>The fields that hold component ids, such as a highlight's <c>components</c>; without them, the action points at nothing.</summary>
    public SpecReferences<TSpec>? References { get; init; }

    /// <summary>The effects the action applies, such as a highlight emphasizing its components; without them, it applies none.</summary>
    public StepEffects<TSpec>? Effects { get; init; }

    /// <summary>Where the action's view goes, such as to the right of a component; without it, the view isn't placed.</summary>
    public SpecPlace<TSpec>? Place { get; init; }

    /// <summary>What the action is for and what its fields mean, for the AI; without it, only its fields' names and types are known.</summary>
    public SpecDescriptor<TSpec>? Descriptor { get; init; }

    /// <inheritdoc/>
    public override Type Spec => typeof(TSpec);

    /// <inheritdoc/>
    public override Side? DefaultSide => Place?.DefaultSide;

    /// <inheritdoc/>
    public override ReadResult<StepActionSpec> Read(JsonElement json, string path)
    {
        try
        {
            return json.Deserialize(Json)!;
        }
        catch (JsonException exception)
        {
            return ReadResult<StepActionSpec>.Fail(JsonPaths.Join(path, exception.Path), exception.Message);
        }
    }

    /// <inheritdoc/>
    public override JsonElement? Write(StepActionSpec spec)
    {
        return spec is TSpec typed ? JsonSerializer.SerializeToElement(typed, Json) : null;
    }

    /// <inheritdoc/>
    public override PieceDescription Describe()
    {
        // The fields every step action has are described once, by the guide.
        var fields = FieldDescription.Describe(typeof(TSpec), Json.Properties.Where(property => property.AttributeProvider is not MemberInfo { DeclaringType: var declaring } || declaring != typeof(StepActionSpec)), (shape, property) => Descriptor?.Meaning(shape, property));
        JsonElement? example = Descriptor?.ExampleSpec is { } shown ? JsonSerializer.SerializeToElement(shown, Json) : null;

        return new PieceDescription(Name, Descriptor?.Purpose, fields, example);
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Problem> Validate(StepActionSpec spec, string path)
    {
        if (Validator is null || spec is not TSpec typed)
            return [];

        return [.. Validator.Validate(typed).Errors.Select(failure => new Problem(JsonPaths.Validation(path, failure.PropertyName), failure.ErrorMessage))];
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Reference> FindReferences(StepActionSpec spec, string path)
    {
        if (spec is not TSpec typed)
            return [];

        var place = Place?.Find(typed);
        IReadOnlyList<Reference> marked = References?.Find(typed) ?? [];
        IReadOnlyList<Reference> anchored = place?.At is Anchor.OnComponent on ? [new Reference(place.AtPath, on.Id, on.Part)] : [];

        return [.. marked.Concat(anchored).Select(reference => reference with { Path = JsonPaths.Property(path, reference.Path) })];
    }

    /// <inheritdoc/>
    public override IReadOnlyList<AppliedEffect> FindEffects(StepActionSpec spec, string path)
    {
        if (Effects is null || spec is not TSpec typed)
            return [];

        return [.. Effects.Find(typed).Select(applied => applied with { Path = JsonPaths.Property(path, applied.Path) })];
    }

    /// <inheritdoc/>
    public override Place? FindPlace(StepActionSpec spec)
    {
        return spec is TSpec typed ? Place?.Find(typed) : null;
    }

    /// <inheritdoc/>
    public override StepActionSpec? Without(StepActionSpec spec, IReadOnlySet<string> ids)
    {
        if (spec is not TSpec typed)
            return spec;

        if (Place?.Find(typed)?.At is Anchor.OnComponent on && ids.Contains(on.Id))
            return null;

        return References is null ? typed : References.Without(typed, ids);
    }
}
