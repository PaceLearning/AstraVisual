using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace AstraVisual;

/// <summary>
/// One type of step action an app has registered, found from JSON by its <see cref="Name"/>.
/// </summary>
public abstract record StepActionRegistration
{
    /// <summary>The action's name in JSON, the word after <c>"do"</c>, such as <c>"highlight"</c>.</summary>
    public required string Name { get; init; }

    /// <summary>
    /// Reads <paramref name="json"/> into this type's record, or adds what is wrong to <paramref name="problems"/> at
    /// <paramref name="path"/> and returns null.
    /// </summary>
    public abstract StepActionSpec? Read(JsonElement json, string path, ICollection<Problem> problems);
}

/// <summary>
/// The registration of one type of step action, which knows the record its JSON is read into.
/// </summary>
/// <typeparam name="TSpec">The record the action's JSON is read into.</typeparam>
public sealed record StepActionRegistration<TSpec> : StepActionRegistration where TSpec : StepActionSpec
{
    /// <summary>The source generated JSON information that reads and writes <typeparamref name="TSpec"/>.</summary>
    public required JsonTypeInfo<TSpec> Json { get; init; }

    /// <inheritdoc/>
    public override StepActionSpec? Read(JsonElement json, string path, ICollection<Problem> problems)
    {
        try
        {
            return json.Deserialize(Json);
        }
        catch (JsonException exception)
        {
            problems.Add(new Problem(JsonPaths.Join(path, exception.Path), exception.Message));
            return null;
        }
    }
}
