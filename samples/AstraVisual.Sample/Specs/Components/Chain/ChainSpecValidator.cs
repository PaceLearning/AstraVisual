using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The chain's own rules: a few short values and a short label.
/// </summary>
public sealed class ChainSpecValidator : AbstractValidator<ChainSpec>
{
    /// <summary>Builds the chain rules.</summary>
    public ChainSpecValidator()
    {
        RuleFor(chain => chain.Items)
            .NotEmpty().WithMessage("A chain needs at least one node.")
            .Must(items => items.Count <= 8).WithMessage("A chain can have at most 8 nodes.");

        RuleForEach(chain => chain.Items)
            .MaximumLength(12).WithMessage("A chain's node value must be 12 characters or fewer.");

        RuleFor(chain => chain.Label)
            .MaximumLength(40).WithMessage("A chain's label must be 40 characters or fewer.");
    }
}
