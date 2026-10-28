using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The trend's own rules: 2 to 12 short labels, one value per label within 0 and the max, and up to 3 events at points
/// that exist.
/// </summary>
public sealed class TrendSpecValidator : AbstractValidator<TrendSpec>
{
    /// <summary>Builds the trend rules.</summary>
    public TrendSpecValidator()
    {
        RuleFor(trend => trend.Labels)
            .Must(labels => labels.Count is >= 2 and <= 12).WithMessage(trend => $"Give trend '{trend.Id}' 2 to 12 labels: it has {trend.Labels.Count}.");

        RuleForEach(trend => trend.Labels)
            .MaximumLength(8).WithMessage(trend => $"Shorten the labels of trend '{trend.Id}' to 8 characters or fewer, such as \"1850\".");

        RuleFor(trend => trend.Values)
            .Must((trend, values) => values.Count == trend.Labels.Count).WithMessage(trend => $"Give trend '{trend.Id}' one value per label: it has {trend.Labels.Count} labels and {trend.Values.Count} values.");

        RuleForEach(trend => trend.Values)
            .GreaterThanOrEqualTo(0).WithMessage(trend => $"Make every value of trend '{trend.Id}' 0 or more.")
            .Must((trend, value) => trend.Max is not { } max || value <= max).WithMessage(trend => $"Make every value of trend '{trend.Id}' at most its max of {trend.Max}, or raise the max.");

        RuleFor(trend => trend.Max)
            .GreaterThan(0).When(trend => trend.Max is not null).WithMessage(trend => $"Give trend '{trend.Id}' a max above 0, or leave it out to use the largest value.");

        RuleFor(trend => trend.Unit)
            .MaximumLength(6).WithMessage(trend => $"Shorten the unit of trend '{trend.Id}' to 6 characters or fewer, such as \"%\".");

        RuleFor(trend => trend.Title)
            .MaximumLength(40).WithMessage(trend => $"Shorten the title of trend '{trend.Id}' to 40 characters or fewer.");

        RuleFor(trend => trend.Events)
            .Must(events => events is null || events.Count <= 3).WithMessage(trend => $"Give trend '{trend.Id}' at most 3 events.");

        RuleForEach(trend => trend.Events)
            .Must((trend, item) => item.At >= 1 && item.At <= trend.Labels.Count).WithMessage((trend, item) => $"Put the event \"{item.Text}\" on trend '{trend.Id}' at a point from 1 to {trend.Labels.Count}: it is at {item.At}.")
            .Must(item => item.Text.Length is >= 1 and <= 24).WithMessage((trend, item) => $"Give the event at {item.At} on trend '{trend.Id}' a text of 1 to 24 characters.");
    }
}
