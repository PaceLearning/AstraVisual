namespace AstraVisual;

/// <summary>
/// Every effect the library and the app have registered, looked up by the effect's type.
/// </summary>
public sealed class EffectCatalog
{
    private readonly Dictionary<Type, EffectRegistration> _effects = [];

    /// <summary>
    /// Builds the catalog; registering the same effect twice keeps one, the first with a check of its own when any has
    /// one, so an app can add a check to an effect the library already registered.
    /// </summary>
    public EffectCatalog(IEnumerable<EffectRegistration> effects)
    {
        // Each effect is weighed against the one already kept for its type, as the loop goes.
        foreach (var effect in effects.Where(effect => !_effects.TryGetValue(effect.Effect, out var earlier) || (effect.Checks && !earlier.Checks)))
            _effects[effect.Effect] = effect;
    }

    /// <summary>Every registered effect.</summary>
    public IReadOnlyCollection<EffectRegistration> All => _effects.Values;

    /// <summary>The registration of <paramref name="effect"/>'s type, or null when it was never registered.</summary>
    public EffectRegistration? Find(Effect effect)
    {
        return _effects.GetValueOrDefault(effect.GetType());
    }
}
