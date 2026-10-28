using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The fill's own rules: a value from 0 to 100.
/// </summary>
public sealed class FillSpecValidator : AbstractValidator<FillSpec>
{
    /// <summary>Builds the fill rules.</summary>
    public FillSpecValidator()
    {
        RuleFor(fill => fill.Value)
            .InclusiveBetween(0, 100).WithMessage("A fill's value goes from 0 to 100.");
    }
}
