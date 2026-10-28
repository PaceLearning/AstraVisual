using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The callout's own rules: it has to say something, briefly.
/// </summary>
public sealed class CalloutSpecValidator : AbstractValidator<CalloutSpec>
{
    /// <summary>Builds the callout rules.</summary>
    public CalloutSpecValidator()
    {
        RuleFor(callout => callout.Text)
            .NotEmpty().WithMessage("A callout needs some text.")
            .MaximumLength(200).WithMessage("A callout's text must be 200 characters or fewer.");
    }
}
