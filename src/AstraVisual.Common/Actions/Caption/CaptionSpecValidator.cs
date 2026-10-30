using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The caption's own rules: it has to say something, briefly.
/// </summary>
public sealed class CaptionSpecValidator : AbstractValidator<CaptionSpec>
{
    /// <summary>Builds the caption rules.</summary>
    public CaptionSpecValidator()
    {
        RuleFor(caption => caption.Text)
            .NotEmpty().WithMessage("A caption needs some text.")
            .MaximumLength(160).WithMessage("A caption's text must be 160 characters or fewer.");
    }
}
