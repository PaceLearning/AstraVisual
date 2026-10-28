using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The equation's own rules: a few terms on each side, each a well formed formula with a small coefficient, and a short
/// label.
/// </summary>
public sealed class EquationSpecValidator : AbstractValidator<EquationSpec>
{
    /// <summary>Builds the equation rules.</summary>
    public EquationSpecValidator()
    {
        RuleFor(equation => equation.Reactants)
            .NotEmpty().WithMessage("An equation needs at least one reactant.")
            .Must(terms => terms.Count <= 6).WithMessage("An equation can have at most 6 reactants.");

        RuleFor(equation => equation.Products)
            .NotEmpty().WithMessage("An equation needs at least one product.")
            .Must(terms => terms.Count <= 6).WithMessage("An equation can have at most 6 products.");

        RuleForEach(equation => equation.Reactants).SetValidator(new TermValidator());
        RuleForEach(equation => equation.Products).SetValidator(new TermValidator());

        RuleFor(equation => equation.Label)
            .MaximumLength(40).WithMessage("An equation's label must be 40 characters or fewer.");
    }

    private sealed class TermValidator : AbstractValidator<EquationTerm>
    {
        public TermValidator()
        {
            RuleFor(term => term.Formula)
                .Must(Formulas.IsWellFormed).WithMessage(term => $"The formula '{term.Formula}' needs element symbols with optional counts, bracket groups with a count after them, an optional charge after a caret such as SO4^2-, and an optional state at the end such as (aq), in at most {Formulas.MaxLength} characters.");

            RuleFor(term => term.Coefficient)
                .InclusiveBetween(1, 20).When(term => term.Coefficient is not null).WithMessage("A term's coefficient goes from 1 to 20.");
        }
    }
}
