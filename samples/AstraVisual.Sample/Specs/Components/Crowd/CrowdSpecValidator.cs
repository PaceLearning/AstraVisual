using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The crowd's own rules: a count from 1 to 40, a short charge and a short label.
/// </summary>
public sealed class CrowdSpecValidator : AbstractValidator<CrowdSpec>
{
    /// <summary>Builds the crowd rules.</summary>
    public CrowdSpecValidator()
    {
        RuleFor(crowd => crowd.Count)
            .InclusiveBetween(1, 40).WithMessage("A crowd's count goes from 1 to 40.");

        RuleFor(crowd => crowd.Charge)
            .MaximumLength(3).WithMessage("A crowd's charge must be 3 characters or fewer, such as 2+.");

        RuleFor(crowd => crowd.Label)
            .MaximumLength(24).WithMessage("A crowd's label must be 24 characters or fewer.");
    }
}
