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
    /// Every effect on <paramref name="board"/> while step <paramref name="step"/> plays, once it has played for
    /// <paramref name="elapsed"/> milliseconds. It folds over the steps before it, taking each step's actions in the order
    /// they start, by <c>"after"</c> and then by place: the effects of an action with <c>"keep"</c> stay on, and any later
    /// action that applies the same type of effect to the same component replaces them, kept or not. Those kept effects
    /// are on from the start of the step, marked <see cref="AppliedEffect.Kept"/>. Then each of the step's own actions
    /// whose <c>"after"</c> has passed applies its effects, in the order they start, each replacing a kept one of its type
    /// on its component. The effects depend only on the board, the step and the time, so jumping straight to a step gives
    /// the same effects as playing up to it. A step that isn't on the board has none.
    /// </summary>
    public IReadOnlyList<AppliedEffect> FindEffects(BoardSpec board, int step, int elapsed)
    {
        var steps = board.Steps ?? [];

        if (step < 0 || step >= steps.Count)
            return [];

        // A step's actions with what each applies, in the order they start.
        Func<int, IEnumerable<(StepActionSpec Action, IReadOnlyList<AppliedEffect> Applied)>> started = i => (steps[i].Actions ?? [])
            .Select((action, j) => (Action: action, Applied: FindEffects(action, $"steps[{i}].actions[{j}]")))
            .OrderBy(each => each.Action.After ?? 0);
        Func<AppliedEffect, IReadOnlyList<AppliedEffect>, bool> replaced = (earlier, later) => later.Any(each => each.Id == earlier.Id && each.Effect.GetType() == earlier.Effect.GetType());
        IReadOnlyList<AppliedEffect> kept = [];

        foreach (var (action, applied) in Enumerable.Range(0, step).SelectMany(started))
            kept = [.. kept.Where(earlier => !replaced(earlier, applied)), .. action.Keep == true ? applied.Select(each => each with { Kept = true }) : []];

        IReadOnlyList<AppliedEffect> own = [.. started(step).Where(each => (each.Action.After ?? 0) <= elapsed).SelectMany(each => each.Applied)];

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
