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
                throw new InvalidOperationException($"Two step actions are registered as '{stepAction.Name}'. Each step action needs its own name.");
        }
    }

    /// <summary>Every registered step action.</summary>
    public IReadOnlyCollection<StepActionRegistration> All => _stepActions.Values;

    /// <summary>The step action registered as <paramref name="name"/>, or null when there is none.</summary>
    public StepActionRegistration? Find(string name)
    {
        return _stepActions.GetValueOrDefault(name);
    }

    /// <summary>The registration <paramref name="stepAction"/> was read with, or null when there is none.</summary>
    public StepActionRegistration? Find(StepActionSpec stepAction)
    {
        return _stepActions.Values.FirstOrDefault(registration => registration.Spec == stepAction.GetType());
    }

    /// <summary>
    /// Checks <paramref name="stepAction"/> against the rules of the registration it was read with, giving back what is
    /// wrong at <paramref name="path"/>.
    /// </summary>
    public IReadOnlyList<Problem> Validate(StepActionSpec stepAction, string path)
    {
        var registration = _stepActions.Values.FirstOrDefault(registration => registration.Spec == stepAction.GetType());

        return registration?.Validate(stepAction, path) ?? [];
    }

    /// <summary>
    /// Every component id <paramref name="stepAction"/> points at, found through the registration it was read with, at
    /// its path inside <paramref name="path"/>.
    /// </summary>
    public IReadOnlyList<Reference> FindReferences(StepActionSpec stepAction, string path)
    {
        var registration = _stepActions.Values.FirstOrDefault(registration => registration.Spec == stepAction.GetType());

        return registration?.FindReferences(stepAction, path) ?? [];
    }

    /// <summary>
    /// Every effect <paramref name="stepAction"/> applies, found through the registration it was read with, with each
    /// target's path inside <paramref name="path"/>.
    /// </summary>
    public IReadOnlyList<AppliedEffect> FindEffects(StepActionSpec stepAction, string path)
    {
        var registration = _stepActions.Values.FirstOrDefault(registration => registration.Spec == stepAction.GetType());

        return registration?.FindEffects(stepAction, path) ?? [];
    }

    /// <summary>
    /// Every effect on <paramref name="board"/> while the state named <paramref name="state"/> plays, once it has played
    /// for <paramref name="elapsed"/> milliseconds, reached by the default order of <see cref="StateOrder"/>. It folds over
    /// the states before it in that order, taking the actions each one starts, those of the parents entered with it and
    /// then its own, in the order they start, by <c>"after"</c> and then by place: the effects of an action with
    /// <c>"keep"</c> stay on, and any later action that applies the same type of effect to the same component replaces
    /// them, kept or not. Those kept effects are on from the start of the state, marked <see cref="AppliedEffect.Kept"/>.
    /// Then every action playing in the state whose start has passed applies its effects, in the order they start, each
    /// replacing a kept one of its type on its component: the actions of a parent entered earlier, which play from the
    /// start, and those of the parents entered with it and its own, each from its <c>"after"</c>. The effects depend only
    /// on the board, the state and the time, so jumping straight to a state gives the same effects as playing up to it.
    /// A state that isn't on the board, or a parent, which is never current on its own, has none.
    /// </summary>
    public IReadOnlyList<AppliedEffect> FindEffects(BoardSpec board, string state, int elapsed)
    {
        var order = StateOrder.Find(board);
        var at = order.Select(each => each.Name).ToList().IndexOf(state);

        if (at < 0)
            return [];

        // The actions playing in a state with what each applies, in the order they start.
        Func<IEnumerable<PlayingAction>, IEnumerable<(PlayingAction Playing, IReadOnlyList<AppliedEffect> Applied)>> started = playing => playing
            .Select(each => (Playing: each, Applied: FindEffects(each.Action, each.Path)))
            .OrderBy(each => each.Playing.Starts);
        Func<AppliedEffect, IReadOnlyList<AppliedEffect>, bool> replaced = (earlier, later) => later.Any(each => each.Id == earlier.Id && each.Effect.GetType() == earlier.Effect.GetType());
        IReadOnlyList<AppliedEffect> kept = [];

        foreach (var (playing, applied) in order.Take(at).SelectMany(earlier => started(earlier.Actions.Where(each => !each.Carried))))
            kept = [.. kept.Where(earlier => !replaced(earlier, applied)), .. playing.Action.Keep == true ? applied.Select(each => each with { Kept = true }) : []];

        IReadOnlyList<AppliedEffect> own = [.. started(order[at].Actions).Where(each => each.Playing.Starts <= elapsed).SelectMany(each => each.Applied)];

        return [.. kept.Where(earlier => !replaced(earlier, own)), .. own];
    }

    /// <summary>
    /// Reads one step action, picking its record by <c>"do"</c>, or gives back what is wrong at
    /// <paramref name="path"/>.
    /// </summary>
    public ReadResult<StepActionSpec> Read(JsonElement json, string path)
    {
        var actions = string.Join(", ", _stepActions.Keys);

        if (json.ValueKind != JsonValueKind.Object)
            return ReadResult<StepActionSpec>.Fail(path, "A step action must be a JSON object.");

        var doPath = JsonPaths.Property(path, "do");

        if (!json.TryGetProperty("do", out var @do) || @do.ValueKind != JsonValueKind.String)
            return ReadResult<StepActionSpec>.Fail(doPath, $"A step action needs a \"do\" saying what it does. The step actions are: {actions}.");

        var name = @do.GetString()!;

        if (Find(name) is not { } registration)
            return ReadResult<StepActionSpec>.Fail(doPath, $"There is no step action '{name}'. The step actions are: {actions}.");

        return registration.Read(json, path);
    }
}
