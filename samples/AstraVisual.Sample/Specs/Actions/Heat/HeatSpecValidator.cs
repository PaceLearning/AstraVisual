using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The heat's own rules: a level from 0 to 100.
/// </summary>
public sealed class HeatSpecValidator : AbstractValidator<HeatSpec>
{
    /// <summary>Builds the heat rules.</summary>
    public HeatSpecValidator()
    {
        RuleFor(heat => heat.Level)
            .InclusiveBetween(0, 100).WithMessage("A heat's level goes from 0 to 100.");
    }
}
