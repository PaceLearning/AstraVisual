using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The pointer's own rules: a word or two at most.
/// </summary>
public sealed class PointSpecValidator : AbstractValidator<PointSpec>
{
    /// <summary>Builds the pointer rules.</summary>
    public PointSpecValidator()
    {
        RuleFor(point => point.Text)
            .MaximumLength(40).WithMessage("A pointer's text must be 40 characters or fewer.");
    }
}
