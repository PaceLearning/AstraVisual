using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The code's own rules: some code, not a whole file, with short names above it.
/// </summary>
public sealed class CodeSpecValidator : AbstractValidator<CodeSpec>
{
    /// <summary>Builds the code rules.</summary>
    public CodeSpecValidator()
    {
        RuleFor(code => code.Code)
            .NotEmpty().WithMessage("A code box needs some code.")
            .MaximumLength(2000).WithMessage("A code box's code must be 2000 characters or fewer.");

        RuleFor(code => code.Language)
            .MaximumLength(20).WithMessage("A code box's language must be 20 characters or fewer.");

        RuleFor(code => code.Title)
            .MaximumLength(40).WithMessage("A code box's title must be 40 characters or fewer.");
    }
}
