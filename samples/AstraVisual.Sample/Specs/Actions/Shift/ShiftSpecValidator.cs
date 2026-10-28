using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The shift's own rules: at least one count, none below zero, and 1 to 100 individuals in all.
/// </summary>
public sealed class ShiftSpecValidator : AbstractValidator<ShiftSpec>
{
    /// <summary>Builds the shift rules.</summary>
    public ShiftSpecValidator()
    {
        RuleFor(shift => shift.Counts)
            .NotEmpty().WithMessage("A shift needs one count per trait.")
            .Must(counts => counts.Sum() is >= 1 and <= 100).WithMessage("A shift's counts must add up to 1 to 100.");

        RuleForEach(shift => shift.Counts)
            .GreaterThanOrEqualTo(0).WithMessage("A shift's count is 0 or more.");
    }
}
