using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The balance's own rules: at least one coefficient, not too many, each a small whole number from 1.
/// </summary>
public sealed class BalanceSpecValidator : AbstractValidator<BalanceSpec>
{
    /// <summary>Builds the balance rules.</summary>
    public BalanceSpecValidator()
    {
        RuleFor(balance => balance.Coefficients)
            .NotEmpty().WithMessage("A balance needs at least one coefficient.")
            .Must(coefficients => coefficients.Count <= 12).WithMessage("A balance can set at most 12 coefficients.");

        RuleForEach(balance => balance.Coefficients)
            .InclusiveBetween(1, 20).WithMessage("A balance's coefficients go from 1 to 20.");
    }
}
