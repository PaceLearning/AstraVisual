using FluentValidation;
using FluentValidation.Results;

namespace AstraVisual;

/// <summary>
/// Checks a board that was read fine against the rules the core knows on its own: component ids are unique, cameras
/// and the fields an app marked as references point at components on the board, and a canvas has a size. Failures are
/// at the same paths as reading problems, such as <c>components[4].id</c>.
/// </summary>
public sealed class BoardValidator : AbstractValidator<BoardSpec>
{
    private readonly ComponentCatalog _components;
    private readonly StepActionCatalog _stepActions;

    /// <summary>Builds the board rules, with the catalogs that know which fields of each piece hold component ids.</summary>
    public BoardValidator(ComponentCatalog components, StepActionCatalog stepActions)
    {
        _components = components;
        _stepActions = stepActions;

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
    /// Adds a failure for each repeated component id, and for each camera id or reference in a component or step action
    /// that is not on the board.
    /// </summary>
    private void CheckIds(BoardSpec board, ValidationContext<BoardSpec> context)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);

        for (var i = 0; i < board.Components.Count; i++)
        {
            var id = board.Components[i].Id;

            if (!ids.Add(id))
                context.AddFailure(new ValidationFailure($"components[{i}].id", $"There is already a component '{id}'. Each component needs its own id."));
        }

        for (var i = 0; i < board.Components.Count; i++)
        {
            foreach (var reference in _components.FindReferences(board.Components[i], $"components[{i}]"))
            {
                if (!ids.Contains(reference.Id))
                    context.AddFailure(new ValidationFailure(reference.Path, $"There is no component '{reference.Id}' on the board."));
            }
        }

        for (var i = 0; i < (board.Steps?.Count ?? 0); i++)
        {
            var camera = board.Steps![i].Camera;
            var actions = board.Steps[i].Do ?? [];

            for (var j = 0; j < (camera?.Count ?? 0); j++)
            {
                if (!ids.Contains(camera![j]))
                    context.AddFailure(new ValidationFailure($"steps[{i}].camera[{j}]", $"There is no component '{camera[j]}' on the board."));
            }

            for (var j = 0; j < actions.Count; j++)
            {
                foreach (var reference in _stepActions.FindReferences(actions[j], $"steps[{i}].do[{j}]"))
                {
                    if (!ids.Contains(reference.Id))
                        context.AddFailure(new ValidationFailure(reference.Path, $"There is no component '{reference.Id}' on the board."));
                }
            }
        }
    }
}
