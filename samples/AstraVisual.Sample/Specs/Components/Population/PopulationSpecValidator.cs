using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The population's own rules: a few named traits, one count per trait adding up to 1 to 100, and a short label.
/// </summary>
public sealed class PopulationSpecValidator : AbstractValidator<PopulationSpec>
{
    /// <summary>Builds the population rules.</summary>
    public PopulationSpecValidator()
    {
        RuleFor(population => population.Traits)
            .Must(traits => traits.Count is >= 2 and <= 4).WithMessage("A population needs 2 to 4 traits.");

        RuleForEach(population => population.Traits)
            .Must(trait => trait.Name.Length is >= 1 and <= 16).WithMessage("A population trait's name must be 1 to 16 characters.");

        RuleFor(population => population.Counts)
            .Must((population, counts) => counts.Count == population.Traits.Count).WithMessage("A population needs one count per trait.")
            .Must(counts => counts.Sum() is >= 1 and <= 100).WithMessage("A population's counts must add up to 1 to 100.");

        RuleForEach(population => population.Counts)
            .GreaterThanOrEqualTo(0).WithMessage("A population's count is 0 or more.");

        RuleFor(population => population.Label)
            .MaximumLength(40).WithMessage("A population's label must be 40 characters or fewer.");

        RuleFor(population => population.Tone)
            .InclusiveBetween(0, 100).WithMessage(population => $"Give population '{population.Id}' a tone from 0 (palest) to 100 (darkest); it has {population.Tone}.");
    }
}
