using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Every step action an app has registered, looked up by its name in JSON.
/// </summary>
public sealed class StepActionCatalog
{
    private readonly Dictionary<string, StepActionRegistration> _stepActions = new(StringComparer.Ordinal);

    /// <summary>Builds the catalog, refusing two step actions with the same name.</summary>
    public StepActionCatalog(IEnumerable<StepActionRegistration> stepActions)
    {
        foreach (var stepAction in stepActions)
        {
            if (!_stepActions.TryAdd(stepAction.Name, stepAction))
            {
                throw new InvalidOperationException($"Two step actions are registered as '{stepAction.Name}'. Each step action needs its own name.");
            }
        }
    }

    /// <summary>Every registered step action.</summary>
    public IReadOnlyCollection<StepActionRegistration> All => _stepActions.Values;

    /// <summary>The step action registered as <paramref name="name"/>, or null when there is none.</summary>
    public StepActionRegistration? Find(string name)
    {
        return _stepActions.GetValueOrDefault(name);
    }

    /// <summary>
    /// Reads one step action, picking its record by <c>"do"</c>, or adds what is wrong to <paramref name="problems"/>
    /// at <paramref name="path"/> and returns null.
    /// </summary>
    public StepActionSpec? Read(JsonElement json, string path, ICollection<Problem> problems)
    {
        var actions = string.Join(", ", _stepActions.Keys);

        if (json.ValueKind != JsonValueKind.Object)
        {
            problems.Add(new Problem(path, "A step action must be a JSON object."));
            return null;
        }

        var doPath = JsonPaths.Property(path, "do");

        if (!json.TryGetProperty("do", out var @do) || @do.ValueKind != JsonValueKind.String)
        {
            problems.Add(new Problem(doPath, $"A step action needs a \"do\" saying what it does. The step actions are: {actions}."));
            return null;
        }

        var name = @do.GetString()!;

        if (Find(name) is not { } registration)
        {
            problems.Add(new Problem(doPath, $"There is no step action '{name}'. The step actions are: {actions}."));
            return null;
        }

        return registration.Read(json, path, problems);
    }
}
