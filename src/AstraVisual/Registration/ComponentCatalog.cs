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
                throw new InvalidOperationException($"Two components are registered as '{component.Name}'. Each component needs its own name.");
        }
    }

    /// <summary>Every registered component.</summary>
    public IReadOnlyCollection<ComponentRegistration> All => _components.Values;

    /// <summary>The component registered as <paramref name="name"/>, or null when there is none.</summary>
    public ComponentRegistration? Find(string name)
    {
        return _components.GetValueOrDefault(name);
    }

    /// <summary>The registration <paramref name="component"/> was read with, or null when there is none.</summary>
    public ComponentRegistration? Find(ComponentSpec component)
    {
        return _components.Values.FirstOrDefault(registration => registration.Spec == component.GetType());
    }

    /// <summary>Every component whose view reacts to <typeparamref name="TEffect"/>.</summary>
    public IReadOnlyList<ComponentRegistration> Supporting<TEffect>() where TEffect : Effect
    {
        return Supporting(new EffectRegistration<TEffect>());
    }

    /// <summary>
    /// Every component whose view reacts to the effect <paramref name="effect"/> registers, every component when the
    /// board carries the effect out by itself, and every line when the canvas carries it out on lines.
    /// </summary>
    public IReadOnlyList<ComponentRegistration> Supporting(EffectRegistration effect)
    {
        return [.. _components.Values.Where(registration => effect.ByBoard || (effect.OnLines && registration.IsLine) || (registration.View is { } view && effect.IsSupportedBy(view)))];
    }

    /// <summary>
    /// Checks <paramref name="component"/> against the rules of the registration it was read with, giving back what is
    /// wrong at <paramref name="path"/>.
    /// </summary>
    public IReadOnlyList<Problem> Validate(ComponentSpec component, string path)
    {
        var registration = _components.Values.FirstOrDefault(registration => registration.Spec == component.GetType());

        return registration?.Validate(component, path) ?? [];
    }

    /// <summary>
    /// Every component id <paramref name="component"/> points at, found through the registration it was read with, at
    /// its path inside <paramref name="path"/>.
    /// </summary>
    public IReadOnlyList<Reference> FindReferences(ComponentSpec component, string path)
    {
        var registration = _components.Values.FirstOrDefault(registration => registration.Spec == component.GetType());

        return registration?.FindReferences(component, path) ?? [];
    }

    /// <summary>
    /// Reads one component, picking its record by <c>"type"</c>, or gives back what is wrong at
    /// <paramref name="path"/>.
    /// </summary>
    public ReadResult<ComponentSpec> Read(JsonElement json, string path)
    {
        var types = string.Join(", ", _components.Keys);

        if (json.ValueKind != JsonValueKind.Object)
            return ReadResult<ComponentSpec>.Fail(path, "A component must be a JSON object.");

        var typePath = JsonPaths.Property(path, "type");

        if (!json.TryGetProperty("type", out var type) || type.ValueKind != JsonValueKind.String)
            return ReadResult<ComponentSpec>.Fail(typePath, $"A component needs a \"type\" saying what it is. The types are: {types}.");

        var name = type.GetString()!;

        if (Find(name) is not { } registration)
            return ReadResult<ComponentSpec>.Fail(typePath, $"There is no component '{name}'. The types are: {types}.");

        return registration.Read(json, path);
    }
}
