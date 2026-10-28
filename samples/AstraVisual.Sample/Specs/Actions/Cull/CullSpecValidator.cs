using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The cull's own rules: one count per trait, none below zero, and at least one individual dies.
/// </summary>
public sealed class CullSpecValidator : AbstractValidator<CullSpec>
{
    /// <summary>Builds the cull rules.</summary>
    public CullSpecValidator()
    {
        RuleFor(cull => cull.Counts)
            .NotEmpty().WithMessage(cull => $"Give the cull on '{cull.Component}' one count per trait, such as [18, 1].")
            .Must(counts => counts.Any(count => count > 0)).WithMessage(cull => $"Give the cull on '{cull.Component}' at least one count above 0, or leave the cull out.");

        RuleForEach(cull => cull.Counts)
            .GreaterThanOrEqualTo(0).WithMessage(cull => $"Make every count in the cull on '{cull.Component}' 0 or more.");
    }
}
