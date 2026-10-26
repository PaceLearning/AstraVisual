using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Every component an app has registered, looked up by its name in JSON.
/// </summary>
public sealed class ComponentCatalog
{
    private readonly Dictionary<string, ComponentRegistration> _components = new(StringComparer.Ordinal);

    /// <summary>Builds the catalog, refusing two components with the same name.</summary>
    public ComponentCatalog(IEnumerable<ComponentRegistration> components)
    {
        foreach (var component in components)
        {
            if (!_components.TryAdd(component.Name, component))
            {
                throw new InvalidOperationException($"Two components are registered as '{component.Name}'. Each component needs its own name.");
            }
        }
    }

    /// <summary>Every registered component.</summary>
    public IReadOnlyCollection<ComponentRegistration> All => _components.Values;

    /// <summary>The component registered as <paramref name="name"/>, or null when there is none.</summary>
    public ComponentRegistration? Find(string name)
    {
        return _components.GetValueOrDefault(name);
    }

    /// <summary>
    /// Reads one component, picking its record by <c>"type"</c>, or adds what is wrong to <paramref name="problems"/>
    /// at <paramref name="path"/> and returns null.
    /// </summary>
    public ComponentSpec? Read(JsonElement json, string path, ICollection<Problem> problems)
    {
        var types = string.Join(", ", _components.Keys);

        if (json.ValueKind != JsonValueKind.Object)
        {
            problems.Add(new Problem(path, "A component must be a JSON object."));
            return null;
        }

        var typePath = JsonPaths.Property(path, "type");

        if (!json.TryGetProperty("type", out var type) || type.ValueKind != JsonValueKind.String)
        {
            problems.Add(new Problem(typePath, $"A component needs a \"type\" saying what it is. The types are: {types}."));
            return null;
        }

        var name = type.GetString()!;

        if (Find(name) is not { } registration)
        {
            problems.Add(new Problem(typePath, $"There is no component '{name}'. The types are: {types}."));
            return null;
        }

        return registration.Read(json, path, problems);
    }
}
