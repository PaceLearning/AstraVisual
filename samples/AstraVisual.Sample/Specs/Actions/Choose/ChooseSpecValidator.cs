using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The question's own rules: a short question and two to four short, different answers to press.
/// </summary>
public sealed class ChooseSpecValidator : AbstractValidator<ChooseSpec>
{
    /// <summary>Builds the question rules.</summary>
    public ChooseSpecValidator()
    {
        RuleFor(choose => choose.Text)
            .NotEmpty().WithMessage("A choose needs a question.")
            .MaximumLength(120).WithMessage("A choose's question must be 120 characters or fewer.");

        RuleFor(choose => choose.Options)
            .Must(options => options.Count is >= 2 and <= 4).WithMessage("A choose needs two to four options.")
            .Must(options => options.Distinct().Count() == options.Count).WithMessage("A choose's options must differ, since the answer is the option's words.");

        RuleForEach(choose => choose.Options)
            .Must(option => option.Length is > 0 and <= 30).WithMessage("A choose's option must be 1 to 30 characters.");
    }
}
