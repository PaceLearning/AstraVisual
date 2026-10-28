using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The lattice's own rules: two short ion formulas, each with a charge of the right sign after a caret, a grid small
/// enough to draw, and a short label.
/// </summary>
public sealed class LatticeSpecValidator : AbstractValidator<LatticeSpec>
{
    /// <summary>Builds the lattice rules.</summary>
    public LatticeSpecValidator()
    {
        RuleFor(lattice => lattice.Cation)
            .MaximumLength(8).WithMessage("A lattice's cation must be 8 characters or fewer, such as Mg^2+.")
            .Matches(@"^[A-Z][A-Za-z0-9()]*\^[1-9]?\+$").WithMessage(lattice => $"The cation '{lattice.Cation}' needs a positive charge after a caret, such as Na^+ or Mg^2+.");

        RuleFor(lattice => lattice.Anion)
            .MaximumLength(8).WithMessage("A lattice's anion must be 8 characters or fewer, such as O^2-.")
            .Matches(@"^[A-Z][A-Za-z0-9()]*\^[1-9]?-$").WithMessage(lattice => $"The anion '{lattice.Anion}' needs a negative charge after a caret, such as Cl^- or O^2-.");

        RuleFor(lattice => lattice.Rows)
            .InclusiveBetween(2, 8).WithMessage("A lattice has from 2 to 8 rows.");

        RuleFor(lattice => lattice.Columns)
            .InclusiveBetween(2, 10).WithMessage("A lattice has from 2 to 10 columns.");

        RuleFor(lattice => lattice.Label)
            .MaximumLength(40).WithMessage("A lattice's label must be 40 characters or fewer.");
    }
}
