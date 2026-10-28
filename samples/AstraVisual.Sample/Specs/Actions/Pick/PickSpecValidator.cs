using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The pick's own rules: at least one position, each counting from 1.
/// </summary>
public sealed class PickSpecValidator : AbstractValidator<PickSpec>
{
    /// <summary>Builds the pick rules.</summary>
    public PickSpecValidator()
    {
        RuleFor(pick => pick.Positions)
            .NotEmpty().WithMessage("A pick needs at least one position.");

        RuleForEach(pick => pick.Positions)
            .GreaterThan(0).WithMessage("A pick's positions count from 1.");
    }
}
