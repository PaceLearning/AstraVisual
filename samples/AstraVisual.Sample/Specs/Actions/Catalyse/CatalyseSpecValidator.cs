using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The catalyse's own rules: a new barrier that is lower than the old one but still there.
/// </summary>
public sealed class CatalyseSpecValidator : AbstractValidator<CatalyseSpec>
{
    /// <summary>Builds the catalyse rules.</summary>
    public CatalyseSpecValidator()
    {
        RuleFor(catalyse => catalyse.To)
            .InclusiveBetween(10, 90).When(catalyse => catalyse.To is not null).WithMessage("A catalyse's to goes from 10 to 90, as a percent of the original barrier.");
    }
}
