using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The quote's own rules: some words, not too many, and a short name.
/// </summary>
public sealed class QuoteSpecValidator : AbstractValidator<QuoteSpec>
{
    /// <summary>Builds the quote rules.</summary>
    public QuoteSpecValidator()
    {
        RuleFor(quote => quote.Text)
            .NotEmpty().WithMessage("A quote needs some words.")
            .MaximumLength(240).WithMessage("A quote's text must be 240 characters or fewer.");

        RuleFor(quote => quote.Author)
            .MaximumLength(60).WithMessage("A quote's author must be 60 characters or fewer.");
    }
}
