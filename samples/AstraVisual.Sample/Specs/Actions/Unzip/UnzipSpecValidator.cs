using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The unzip's own rules: the first base counts from 1.
/// </summary>
public sealed class UnzipSpecValidator : AbstractValidator<UnzipSpec>
{
    /// <summary>Builds the unzip rules.</summary>
    public UnzipSpecValidator()
    {
        RuleFor(unzip => unzip.From)
            .GreaterThan(0).When(unzip => unzip.From is not null).WithMessage("An unzip's from counts from 1.");
    }
}
