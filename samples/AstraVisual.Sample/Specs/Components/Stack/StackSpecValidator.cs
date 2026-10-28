using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The stack's own rules: a few short layers and a short label.
/// </summary>
public sealed class StackSpecValidator : AbstractValidator<StackSpec>
{
    /// <summary>Builds the stack rules.</summary>
    public StackSpecValidator()
    {
        RuleFor(stack => stack.Layers)
            .NotEmpty().WithMessage("A stack needs at least one layer.")
            .Must(layers => layers.Count <= 10).WithMessage("A stack can have at most 10 layers.");

        RuleForEach(stack => stack.Layers)
            .NotEmpty().WithMessage("A stack's layer needs a name.")
            .MaximumLength(30).WithMessage("A stack's layer must be 30 characters or fewer.");

        RuleFor(stack => stack.Label)
            .MaximumLength(40).WithMessage("A stack's label must be 40 characters or fewer.");
    }
}
