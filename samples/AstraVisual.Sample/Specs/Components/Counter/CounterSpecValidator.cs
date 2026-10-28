using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The counter's own rules: a short unit and a short label.
/// </summary>
public sealed class CounterSpecValidator : AbstractValidator<CounterSpec>
{
    /// <summary>Builds the counter rules.</summary>
    public CounterSpecValidator()
    {
        RuleFor(counter => counter.Unit)
            .MaximumLength(12).WithMessage("A counter's unit must be 12 characters or fewer.");

        RuleFor(counter => counter.Label)
            .MaximumLength(40).WithMessage("A counter's label must be 40 characters or fewer.");
    }
}
