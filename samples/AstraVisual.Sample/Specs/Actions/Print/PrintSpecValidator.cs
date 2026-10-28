using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The print's own rules: a screenful of short lines at most.
/// </summary>
public sealed class PrintSpecValidator : AbstractValidator<PrintSpec>
{
    /// <summary>Builds the print rules.</summary>
    public PrintSpecValidator()
    {
        RuleFor(print => print.Lines)
            .Must(lines => lines.Count <= 12).WithMessage("A print can show at most 12 lines.");

        RuleForEach(print => print.Lines)
            .MaximumLength(80).WithMessage("A print's line must be 80 characters or fewer.");
    }
}
