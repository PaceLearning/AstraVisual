using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The number's own rules: it fits in a circle.
/// </summary>
public sealed class NumberSpecValidator : AbstractValidator<NumberSpec>
{
    /// <summary>Builds the number rules.</summary>
    public NumberSpecValidator()
    {
        RuleFor(number => number.Value)
            .InclusiveBetween(1, 99).WithMessage("A number goes from 1 to 99.");
    }
}
