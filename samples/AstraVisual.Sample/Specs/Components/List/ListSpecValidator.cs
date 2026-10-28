using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The list's own rules: a few short points and a short title.
/// </summary>
public sealed class ListSpecValidator : AbstractValidator<ListSpec>
{
    /// <summary>Builds the list rules.</summary>
    public ListSpecValidator()
    {
        RuleFor(list => list.Title)
            .MaximumLength(40).WithMessage("A list's title must be 40 characters or fewer.");

        RuleFor(list => list.Items)
            .NotEmpty().WithMessage("A list needs at least one item.")
            .Must(items => items.Count <= 12).WithMessage("A list can have at most 12 items.");

        RuleForEach(list => list.Items)
            .NotEmpty().WithMessage("A list's item needs some words.")
            .MaximumLength(80).WithMessage("A list's item must be 80 characters or fewer.");
    }
}
