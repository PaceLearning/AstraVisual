using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The dot and cross diagram's own rules: a few atoms with real looking symbols inside the box, bonds that join two
/// different atoms that exist, no atom sharing more electrons than it brings, and a short label.
/// </summary>
public sealed class DotcrossSpecValidator : AbstractValidator<DotcrossSpec>
{
    /// <summary>Builds the dot and cross rules.</summary>
    public DotcrossSpecValidator()
    {
        RuleFor(diagram => diagram.Atoms)
            .NotEmpty().WithMessage("A dot and cross diagram needs at least one atom.")
            .Must(atoms => atoms.Count <= 8).WithMessage("A dot and cross diagram can have at most 8 atoms.");

        RuleForEach(diagram => diagram.Atoms).SetValidator(new AtomValidator());

        RuleFor(diagram => diagram.Bonds)
            .Must(bonds => bonds is null || bonds.Count <= 12).WithMessage("A dot and cross diagram can have at most 12 bonds.");

        RuleForEach(diagram => diagram.Bonds).SetValidator(diagram => new BondValidator(diagram.Atoms.Count));

        RuleFor(diagram => diagram)
            .Custom((diagram, context) =>
            {
                foreach (var problem in Overshared(diagram))
                    context.AddFailure("Bonds", problem);
            });

        RuleFor(diagram => diagram.Label)
            .MaximumLength(40).WithMessage("A dot and cross diagram's label must be 40 characters or fewer.");
    }

    // A sentence for each atom whose bonds take more electrons than it brings, since each bond takes one of its own per order.
    private static IEnumerable<string> Overshared(DotcrossSpec diagram)
    {
        var count = diagram.Atoms.Count;
        var bonds = (diagram.Bonds ?? []).Where(bond => bond.From != bond.To && bond.From >= 1 && bond.From <= count && bond.To >= 1 && bond.To <= count).ToList();

        for (var i = 0; i < diagram.Atoms.Count; i++)
        {
            var atom = diagram.Atoms[i];
            var shared = bonds.Where(bond => bond.From == i + 1 || bond.To == i + 1).Sum(bond => Math.Clamp(bond.Order ?? 1, 1, 3));

            if (shared > atom.Outer)
                yield return $"Atom {i + 1} ({atom.Element}) has outer {atom.Outer} but its bonds share {shared} of its electrons; raise its outer or lower its bond orders, since each bond order takes one of its own electrons.";
        }
    }

    private sealed class AtomValidator : AbstractValidator<DotcrossAtom>
    {
        public AtomValidator()
        {
            RuleFor(atom => atom.Element)
                .Matches("^[A-Z][a-z]?$").WithMessage(atom => $"The element '{atom.Element}' needs to be a symbol of 1 or 2 characters: a capital letter with an optional lowercase one, such as C or Cl.");

            RuleFor(atom => atom.X)
                .InclusiveBetween(0, 100).WithMessage("An atom's x goes from 0 to 100, as a percent of the box.");

            RuleFor(atom => atom.Y)
                .InclusiveBetween(0, 100).WithMessage("An atom's y goes from 0 to 100, as a percent of the box.");

            RuleFor(atom => atom.Outer)
                .InclusiveBetween(0, 8).WithMessage("An atom's outer electrons go from 0 to 8; hydrogen has 1.");
        }
    }

    private sealed class BondValidator : AbstractValidator<DotcrossBond>
    {
        public BondValidator(int atoms)
        {
            RuleFor(bond => bond.From)
                .InclusiveBetween(1, atoms).WithMessage($"A bond's from counts the atoms from 1 to {atoms}.");

            RuleFor(bond => bond.To)
                .InclusiveBetween(1, atoms).WithMessage($"A bond's to counts the atoms from 1 to {atoms}.")
                .NotEqual(bond => bond.From).WithMessage("A bond needs to join two different atoms.");

            RuleFor(bond => bond.Order)
                .InclusiveBetween(1, 3).When(bond => bond.Order is not null).WithMessage("A bond's order goes from 1 to 3.");
        }
    }
}
