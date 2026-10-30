using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The bar chart's own rules: a few bars, one value for each, none below zero.
/// </summary>
public sealed class BarsSpecValidator : AbstractValidator<BarsSpec>
{
    /// <summary>Builds the bar chart rules.</summary>
    public BarsSpecValidator()
    {
        RuleFor(bars => bars.Labels)
            .NotEmpty().WithMessage("A bar chart needs at least one label.")
            .Must(labels => labels.Count <= 8).WithMessage("A bar chart can have at most 8 bars.");

        RuleForEach(bars => bars.Labels)
            .MaximumLength(16).WithMessage("A bar chart's label must be 16 characters or fewer.");

        RuleFor(bars => bars.Values)
            .Must((bars, values) => values.Count == bars.Labels.Count).WithMessage("A bar chart needs one value per label.");

        RuleForEach(bars => bars.Values)
            .GreaterThanOrEqualTo(0).WithMessage("A bar chart's value can't be below 0.");

        RuleFor(bars => bars.Max)
            .GreaterThan(0).When(bars => bars.Max is not null).WithMessage("A bar chart's max needs to be above 0.");

        RuleFor(bars => bars.Title)
            .MaximumLength(40).WithMessage("A bar chart's title must be 40 characters or fewer.");
    }
}
