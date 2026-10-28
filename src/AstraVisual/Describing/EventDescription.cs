using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// What the AI reads about one registered event: its name in JSON, when it is raised, the fields of its match and an
/// example match.
/// </summary>
/// <param name="Name">The event's name in JSON, the word after a handler's <c>"event"</c>, such as <c>"clicked"</c>.</param>
/// <param name="Purpose">When the event is raised and what its source is, or null when it isn't described.</param>
/// <param name="Match">The fields a handler may write under <c>match</c>, or null when the event has no match.</param>
/// <param name="Example">One match as JSON, or null when there is none.</param>
public sealed record EventDescription(string Name, string? Purpose, IReadOnlyList<FieldDescription>? Match, JsonElement? Example);
