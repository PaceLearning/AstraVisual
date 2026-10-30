using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The array's own rules: a few short values and a short label.
/// </summary>
public sealed class ArraySpecValidator : AbstractValidator<ArraySpec>
{
    /// <summary>Builds the array rules.</summary>
    public ArraySpecValidator()
    {
        RuleFor(array => array.Items)
            .NotEmpty().WithMessage("An array needs at least one item.")
            .Must(items => items.Count <= 16).WithMessage("An array can have at most 16 items.");

        RuleForEach(array => array.Items)
            .MaximumLength(12).WithMessage("An array's item must be 12 characters or fewer.");

        RuleFor(array => array.Label)
            .MaximumLength(40).WithMessage("An array's label must be 40 characters or fewer.");
    }
}
