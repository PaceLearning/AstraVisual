using FluentValidation;
using FluentValidation.Results;

namespace AstraVisual;

/// <summary>
/// Checks a board that was read fine against the rules the core knows on its own: component ids are unique, cameras
/// and the fields an app marked as references point at components on the board, every effect a step applies is
/// registered and lands on a component that reacts to it, and a canvas has a size. Failures are at the same paths as
/// reading problems, such as <c>components[4].id</c>.
/// </summary>
public sealed class BoardValidator : AbstractValidator<BoardSpec>
{
    private readonly ComponentCatalog _components;
    private readonly StepActionCatalog _stepActions;
    private readonly EffectCatalog _effects;

    /// <summary>
    /// Builds the board rules, with the catalogs that know which fields of each piece hold component ids, which effects
    /// step actions apply, and which components react to them.
    /// </summary>
    public BoardValidator(ComponentCatalog components, StepActionCatalog stepActions, EffectCatalog effects)
    {
        _components = components;
        _stepActions = stepActions;
        _effects = effects;

        RuleFor(board => board.Canvas!.Width)
            .GreaterThan(0)
            .WithMessage("A canvas needs a width above 0.")
            .OverridePropertyName("canvas.width")
            .When(board => board.Canvas is not null);

        RuleFor(board => board.Canvas!.Height)
            .GreaterThan(0)
            .WithMessage("A canvas needs a height above 0.")
            .OverridePropertyName("canvas.height")
            .When(board => board.Canvas is not null);

        RuleFor(board => board).Custom(CheckIds);
    }

    /// <summary>
    /// Adds a failure for each repeated component id, for each camera id or reference in a component or step action that
    /// is not on the board, and for each effect a step applies that isn't registered or lands on a component that
    /// doesn't react to it.
    /// </summary>
    private void CheckIds(BoardSpec board, ValidationContext<BoardSpec> context)
    {
        var components = new Dictionary<string, ComponentSpec>(StringComparer.Ordinal);

        for (var i = 0; i < board.Components.Count; i++)
        {
            var id = board.Components[i].Id;

            if (!components.TryAdd(id, board.Components[i]))
                context.AddFailure(new ValidationFailure($"components[{i}].id", $"There is already a component '{id}'. Each component needs its own id."));
        }

        for (var i = 0; i < board.Components.Count; i++)
        {
            foreach (var reference in _components.FindReferences(board.Components[i], $"components[{i}]"))
            {
                if (!components.ContainsKey(reference.Id))
                    context.AddFailure(new ValidationFailure(reference.Path, $"There is no component '{reference.Id}' on the board."));
            }
        }

        for (var i = 0; i < (board.Steps?.Count ?? 0); i++)
        {
            var camera = board.Steps![i].Camera;
            var actions = board.Steps[i].Actions ?? [];

            for (var j = 0; j < (camera?.Count ?? 0); j++)
            {
                if (!components.ContainsKey(camera![j]))
                    context.AddFailure(new ValidationFailure($"steps[{i}].camera[{j}]", $"There is no component '{camera[j]}' on the board."));
            }

            for (var j = 0; j < actions.Count; j++)
            {
                var references = _stepActions.FindReferences(actions[j], $"steps[{i}].actions[{j}]");
                var referenced = references.Select(reference => reference.Path).ToHashSet(StringComparer.Ordinal);

                foreach (var reference in references)
                {
                    if (!components.ContainsKey(reference.Id))
                        context.AddFailure(new ValidationFailure(reference.Path, $"There is no component '{reference.Id}' on the board."));
                }

                foreach (var applied in _stepActions.FindEffects(actions[j], $"steps[{i}].actions[{j}]"))
                {
                    var effect = _effects.Find(applied.Effect);
                    var name = applied.Effect.GetType().Name;
                    var found = components.TryGetValue(applied.Id, out var component);
                    var registration = found ? _components.Find(component!) : null;
                    var supported = registration?.View is { } view && effect?.IsSupportedBy(view) == true;
                    var supporting = effect is null ? [] : _components.Supporting(effect).Select(supporter => supporter.Name).ToList();
                    var others = supporting.Count > 0 ? $"Components that can: {string.Join(", ", supporting)}." : "No component can yet.";

                    // A missing id the action also marked as a reference was already reported above.
                    if (!found && !referenced.Contains(applied.Path))
                        context.AddFailure(new ValidationFailure(applied.Path, $"There is no component '{applied.Id}' on the board."));

                    if (found && effect is null)
                        context.AddFailure(new ValidationFailure(applied.Path, $"{name} isn't a registered effect. Register it with AddEffect<{name}>()."));

                    if (found && effect is not null && !supported)
                        context.AddFailure(new ValidationFailure(applied.Path, $"A {registration?.Name ?? "component"} can't react to {name}. {others}"));
                }
            }
        }
    }
}
