using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The punnett's own rules: 2 or 4 short gametes on each side, the same number on both, and short parent labels.
/// </summary>
public sealed class PunnettSpecValidator : AbstractValidator<PunnettSpec>
{
    /// <summary>Builds the punnett rules.</summary>
    public PunnettSpecValidator()
    {
        RuleFor(punnett => punnett.Top)
            .Must(top => top.Count is 2 or 4).WithMessage("A punnett's top needs 2 or 4 gametes.");

        RuleFor(punnett => punnett.Side)
            .Must(side => side.Count is 2 or 4).WithMessage("A punnett's side needs 2 or 4 gametes.")
            .Must((punnett, side) => side.Count == punnett.Top.Count).WithMessage("A punnett's side needs as many gametes as its top.");

        RuleForEach(punnett => punnett.Top)
            .NotEmpty().WithMessage("A punnett's gamete needs letters.")
            .MaximumLength(4).WithMessage("A punnett's gamete must be 4 characters or fewer.");

        RuleForEach(punnett => punnett.Side)
            .NotEmpty().WithMessage("A punnett's gamete needs letters.")
            .MaximumLength(4).WithMessage("A punnett's gamete must be 4 characters or fewer.");

        RuleFor(punnett => punnett.TopLabel)
            .MaximumLength(20).WithMessage("A punnett's top label must be 20 characters or fewer.");

        RuleFor(punnett => punnett.SideLabel)
            .MaximumLength(20).WithMessage("A punnett's side label must be 20 characters or fewer.");
    }
}
