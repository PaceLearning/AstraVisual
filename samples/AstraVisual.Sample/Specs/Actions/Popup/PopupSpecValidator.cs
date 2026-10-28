using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The popup's own rules: it has to say something, briefly.
/// </summary>
public sealed class PopupSpecValidator : AbstractValidator<PopupSpec>
{
    /// <summary>Builds the popup rules.</summary>
    public PopupSpecValidator()
    {
        RuleFor(popup => popup.Text)
            .NotEmpty().WithMessage("A popup needs some text.")
            .MaximumLength(120).WithMessage("A popup's text must be 120 characters or fewer.");
    }
}
