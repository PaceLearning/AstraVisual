using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The icon's own rules: a short label, if any.
/// </summary>
public sealed class IconSpecValidator : AbstractValidator<IconSpec>
{
    /// <summary>Builds the icon rules.</summary>
    public IconSpecValidator()
    {
        RuleFor(icon => icon.Label)
            .MaximumLength(30).WithMessage("An icon's label must be 30 characters or fewer.");
    }
}
