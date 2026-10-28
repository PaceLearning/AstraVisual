using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The window's own rules: a short title and a screenful of words.
/// </summary>
public sealed class WindowSpecValidator : AbstractValidator<WindowSpec>
{
    /// <summary>Builds the window rules.</summary>
    public WindowSpecValidator()
    {
        RuleFor(window => window.Title)
            .MaximumLength(60).WithMessage("A window's title must be 60 characters or fewer.");

        RuleFor(window => window.Body)
            .MaximumLength(600).WithMessage("A window's body must be 600 characters or fewer.");
    }
}
