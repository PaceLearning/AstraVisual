using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The join's own rules: a coming together that isn't too quick or too slow.
/// </summary>
public sealed class JoinSpecValidator : AbstractValidator<JoinSpec>
{
    /// <summary>Builds the join rules.</summary>
    public JoinSpecValidator()
    {
        RuleFor(join => join.Seconds)
            .InclusiveBetween(0.5, 5).When(join => join.Seconds is not null).WithMessage("A join's seconds go from 0.5 to 5.");
    }
}
