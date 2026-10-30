using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The text's own rules: it has to say something, and not too much.
/// </summary>
public sealed class TextSpecValidator : AbstractValidator<TextSpec>
{
    /// <summary>Builds the text rules.</summary>
    public TextSpecValidator()
    {
        RuleFor(text => text.Text)
            .NotEmpty().WithMessage("A text needs some words.")
            .MaximumLength(300).WithMessage("A text must be 300 characters or fewer.");
    }
}
