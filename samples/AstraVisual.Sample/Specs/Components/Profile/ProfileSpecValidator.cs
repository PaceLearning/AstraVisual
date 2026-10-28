using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The profile's own rules: short ledge labels, levels in range, and a hump that rises above both ledges.
/// </summary>
public sealed class ProfileSpecValidator : AbstractValidator<ProfileSpec>
{
    /// <summary>Builds the profile rules.</summary>
    public ProfileSpecValidator()
    {
        RuleFor(profile => profile.Reactants)
            .NotEmpty().WithMessage("A profile needs a reactants label.")
            .MaximumLength(20).WithMessage("A profile's reactants label must be 20 characters or fewer.");

        RuleFor(profile => profile.Products)
            .NotEmpty().WithMessage("A profile needs a products label.")
            .MaximumLength(20).WithMessage("A profile's products label must be 20 characters or fewer.");

        RuleFor(profile => profile.Delta)
            .InclusiveBetween(-100, 100).WithMessage("A profile's delta goes from -100 to 100, as a percent of the plot height.");

        RuleFor(profile => profile.Barrier)
            .InclusiveBetween(10, 100).WithMessage("A profile's barrier goes from 10 to 100, as a percent of the plot height.")
            .GreaterThan(profile => profile.Delta).When(profile => profile.Delta > 0).WithMessage("A profile's barrier needs to be above its delta, so the hump rises above both ledges.");

        RuleFor(profile => profile.Label)
            .MaximumLength(40).WithMessage("A profile's label must be 40 characters or fewer.");
    }
}
