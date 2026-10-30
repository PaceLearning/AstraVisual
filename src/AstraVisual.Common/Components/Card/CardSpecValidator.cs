using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The card's own rules: a short name, and an even shorter line under it.
/// </summary>
public sealed class CardSpecValidator : AbstractValidator<CardSpec>
{
    /// <summary>Builds the card rules.</summary>
    public CardSpecValidator()
    {
        RuleFor(card => card.Label)
            .NotEmpty().WithMessage("A card needs a label.")
            .MaximumLength(30).WithMessage("A card's label must be 30 characters or fewer.");

        RuleFor(card => card.Detail)
            .MaximumLength(60).WithMessage("A card's detail must be 60 characters or fewer.");
    }
}
