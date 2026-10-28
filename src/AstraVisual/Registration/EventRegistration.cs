using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FluentValidation;

namespace AstraVisual;

/// <summary>
/// One event the library or an app has registered, found from a handler's JSON by its <see cref="Name"/> and from a
/// raised event by its type.
/// </summary>
public abstract record EventRegistration
{
    /// <summary>The event's name in JSON, the word after a handler's <c>"event"</c>, such as <c>"answered"</c>.</summary>
    public required string Name { get; init; }

    /// <summary>The record of the event, deriving from <see cref="BoardEvent"/>.</summary>
    public abstract Type Event { get; }

    /// <summary>
    /// The record a handler's <c>match</c> is read into, implementing <see cref="IEventMatch{TEvent}"/>, or null when the
    /// event has no match and every event of its name fits.
    /// </summary>
    public virtual Type? Match => null;

    /// <summary>
    /// Reads a handler's <c>match</c> in <paramref name="json"/> into this event's match record, or gives back what is
    /// wrong at <paramref name="path"/>, such as a match on an event that has none.
    /// </summary>
    public abstract ReadResult<object> ReadMatch(JsonElement json, string path);

    /// <summary>
    /// Writes <paramref name="match"/> as the JSON <see cref="ReadMatch"/> reads, or null when the event has no match or
    /// it isn't of this event's match record.
    /// </summary>
    public virtual JsonElement? WriteMatch(object match)
    {
        return null;
    }

    /// <summary>
    /// Checks <paramref name="match"/> against the match's own rules, giving back what is wrong at <paramref name="path"/>.
    /// </summary>
    public virtual IReadOnlyList<Problem> ValidateMatch(object match, string path)
    {
        return [];
    }

    /// <summary>
    /// Whether <paramref name="raised"/> is this event and fits <paramref name="match"/>, a handler's match read by
    /// <see cref="ReadMatch"/>; a handler without a match, null here, hears every event of this name.
    /// </summary>
    public abstract bool Fits(BoardEvent raised, object? match);

    /// <summary>What the AI reads about this event: its name, when it is raised, its match fields and an example match.</summary>
    public abstract EventDescription Describe();
}

/// <summary>
/// The registration of an event without a match, so a handler for it can only pick it by <c>from</c>.
/// </summary>
/// <typeparam name="TEvent">The record of the event.</typeparam>
public sealed record EventRegistration<TEvent> : EventRegistration where TEvent : BoardEvent
{
    /// <summary>When the event is raised and what its source is, for the AI; without it, only its name is known.</summary>
    public EventDescriptor<TEvent>? Descriptor { get; init; }

    /// <inheritdoc/>
    public override Type Event => typeof(TEvent);

    /// <inheritdoc/>
    public override ReadResult<object> ReadMatch(JsonElement json, string path)
    {
        return ReadResult<object>.Fail(path, $"The event '{Name}' has no match, so a handler for it hears every {Name}. Take match away.");
    }

    /// <inheritdoc/>
    public override bool Fits(BoardEvent raised, object? match)
    {
        return raised is TEvent && match is null;
    }

    /// <inheritdoc/>
    public override EventDescription Describe()
    {
        return new EventDescription(Name, Descriptor?.Purpose, null, null);
    }
}

/// <summary>
/// The registration of an event with a match, which knows the record a handler's <c>match</c> is read into and asks it
/// whether a raised event fits, without reflection.
/// </summary>
/// <typeparam name="TEvent">The record of the event.</typeparam>
/// <typeparam name="TMatch">The record a handler's match is read into.</typeparam>
public sealed record EventRegistration<TEvent, TMatch> : EventRegistration where TEvent : BoardEvent where TMatch : IEventMatch<TEvent>
{
    /// <summary>The source generated JSON information that reads and writes <typeparamref name="TMatch"/>.</summary>
    public required JsonTypeInfo<TMatch> Json { get; init; }

    /// <summary>The match's own rules, such as not giving two fields that fight; without one, nothing beyond reading is checked.</summary>
    public IValidator<TMatch>? Validator { get; init; }

    /// <summary>
    /// When the event is raised and what each match field means, for the AI; without it, only the match fields' names and
    /// types are known.
    /// </summary>
    public EventDescriptor<TEvent, TMatch>? Descriptor { get; init; }

    /// <inheritdoc/>
    public override Type Event => typeof(TEvent);

    /// <inheritdoc/>
    public override Type? Match => typeof(TMatch);

    /// <inheritdoc/>
    public override ReadResult<object> ReadMatch(JsonElement json, string path)
    {
        try
        {
            var match = json.Deserialize(Json);

            if (match is null)
                return ReadResult<object>.Fail(path, $"A match for '{Name}' must be a JSON object.");

            return new ReadResult<object>.Read(match);
        }
        catch (JsonException exception)
        {
            return ReadResult<object>.Fail(JsonPaths.Join(path, exception.Path), exception.Message);
        }
    }

    /// <inheritdoc/>
    public override JsonElement? WriteMatch(object match)
    {
        return match is TMatch typed ? JsonSerializer.SerializeToElement(typed, Json) : null;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Problem> ValidateMatch(object match, string path)
    {
        if (Validator is null || match is not TMatch typed)
            return [];

        return [.. Validator.Validate(typed).Errors.Select(failure => new Problem(JsonPaths.Validation(path, failure.PropertyName), failure.ErrorMessage))];
    }

    /// <inheritdoc/>
    public override bool Fits(BoardEvent raised, object? match)
    {
        if (raised is not TEvent typed)
            return false;

        return match is null || (match is TMatch filter && filter.Fits(typed));
    }

    /// <inheritdoc/>
    public override EventDescription Describe()
    {
        var fields = FieldDescription.Describe(typeof(TMatch), Json.Properties, (shape, property) => Descriptor?.Meaning(shape, property));
        JsonElement? example = Descriptor is { ExampleSpec: { } shown } ? JsonSerializer.SerializeToElement(shown, Json) : null;

        return new EventDescription(Name, Descriptor?.Purpose, fields, example);
    }
}
