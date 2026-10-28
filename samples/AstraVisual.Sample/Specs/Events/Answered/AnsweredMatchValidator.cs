using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The match's own rules: it says one thing, not two that fight.
/// </summary>
public sealed class AnsweredMatchValidator : AbstractValidator<AnsweredMatch>
{
    /// <summary>Builds the match rules.</summary>
    public AnsweredMatchValidator()
    {
        RuleFor(match => match)
            .Must(match => match.Is is null || match.IsNot is null).WithMessage("Give is or isNot, not both.");
    }
}
