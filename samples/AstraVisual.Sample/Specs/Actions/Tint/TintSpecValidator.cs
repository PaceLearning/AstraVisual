using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The tint's own rules: a few positions, each counting from 1.
/// </summary>
public sealed class TintSpecValidator : AbstractValidator<TintSpec>
{
    /// <summary>Builds the tint rules.</summary>
    public TintSpecValidator()
    {
        RuleFor(tint => tint.Positions)
            .NotEmpty().WithMessage("A tint needs at least one position.")
            .Must(positions => positions.Count <= 16).WithMessage("A tint can list at most 16 positions.");

        RuleForEach(tint => tint.Positions)
            .GreaterThan(0).WithMessage("A tint's positions count from 1.");
    }
}
