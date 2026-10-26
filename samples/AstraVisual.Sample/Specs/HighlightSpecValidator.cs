using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The highlight's own rules: it has to highlight something.
/// </summary>
public sealed class HighlightSpecValidator : AbstractValidator<HighlightSpec>
{
    /// <summary>Builds the highlight rules.</summary>
    public HighlightSpecValidator()
    {
        RuleFor(highlight => highlight.Components)
            .NotEmpty().WithMessage("A highlight needs at least one component.");
    }
}
