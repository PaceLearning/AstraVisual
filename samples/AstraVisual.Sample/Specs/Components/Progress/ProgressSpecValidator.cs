using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The progress bar's own rules: a value from 0 to 100 and a short label.
/// </summary>
public sealed class ProgressSpecValidator : AbstractValidator<ProgressSpec>
{
    /// <summary>Builds the progress bar rules.</summary>
    public ProgressSpecValidator()
    {
        RuleFor(progress => progress.Value)
            .InclusiveBetween(0, 100).WithMessage("A progress bar's value goes from 0 to 100.");

        RuleFor(progress => progress.Label)
            .MaximumLength(40).WithMessage("A progress bar's label must be 40 characters or fewer.");
    }
}
