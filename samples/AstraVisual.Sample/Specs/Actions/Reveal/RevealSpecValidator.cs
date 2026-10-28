using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The reveal's own rules: a few positions, each counting from 1.
/// </summary>
public sealed class RevealSpecValidator : AbstractValidator<RevealSpec>
{
    /// <summary>Builds the reveal rules.</summary>
    public RevealSpecValidator()
    {
        RuleFor(reveal => reveal.Positions)
            .Must(positions => positions.Count <= 16).WithMessage("A reveal can list at most 16 positions.");

        RuleForEach(reveal => reveal.Positions)
            .GreaterThan(0).WithMessage("A reveal's positions count from 1.");
    }
}
