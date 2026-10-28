using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The circle's own rules: a short name, and an even shorter line under it.
/// </summary>
public sealed class CircleSpecValidator : AbstractValidator<CircleSpec>
{
    /// <summary>Builds the circle rules.</summary>
    public CircleSpecValidator()
    {
        RuleFor(circle => circle.Label)
            .NotEmpty().WithMessage("A circle needs a label.")
            .MaximumLength(30).WithMessage("A circle's label must be 30 characters or fewer.");

        RuleFor(circle => circle.Detail)
            .MaximumLength(60).WithMessage("A circle's detail must be 60 characters or fewer.");
    }
}
