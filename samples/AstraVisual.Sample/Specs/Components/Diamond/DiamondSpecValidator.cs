using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The diamond's own rules: a short question that fits inside it.
/// </summary>
public sealed class DiamondSpecValidator : AbstractValidator<DiamondSpec>
{
    /// <summary>Builds the diamond rules.</summary>
    public DiamondSpecValidator()
    {
        RuleFor(diamond => diamond.Label)
            .NotEmpty().WithMessage("A diamond needs a label.")
            .MaximumLength(40).WithMessage("A diamond's label must be 40 characters or fewer.");
    }
}
