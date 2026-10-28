using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The molecule's own rules: a few atoms with real looking symbols inside the box, bonds that join two different atoms
/// that exist, and a short label.
/// </summary>
public sealed class MoleculeSpecValidator : AbstractValidator<MoleculeSpec>
{
    /// <summary>Builds the molecule rules.</summary>
    public MoleculeSpecValidator()
    {
        RuleFor(molecule => molecule.Atoms)
            .NotEmpty().WithMessage("A molecule needs at least one atom.")
            .Must(atoms => atoms.Count <= 30).WithMessage("A molecule can have at most 30 atoms.");

        RuleForEach(molecule => molecule.Atoms).SetValidator(new AtomValidator());

        RuleFor(molecule => molecule.Bonds)
            .Must(bonds => bonds is null || bonds.Count <= 40).WithMessage("A molecule can have at most 40 bonds.");

        RuleForEach(molecule => molecule.Bonds).SetValidator(molecule => new BondValidator(molecule.Atoms.Count));

        RuleFor(molecule => molecule.Label)
            .MaximumLength(40).WithMessage("A molecule's label must be 40 characters or fewer.");
    }

    private sealed class AtomValidator : AbstractValidator<MoleculeAtom>
    {
        public AtomValidator()
        {
            RuleFor(atom => atom.Element)
                .Matches("^[A-Z][a-z]?$").WithMessage(atom => $"The element '{atom.Element}' needs to be a symbol: a capital letter with an optional lowercase one, such as C or Cl.");

            RuleFor(atom => atom.X)
                .InclusiveBetween(0, 100).WithMessage("An atom's x goes from 0 to 100, as a percent of the box.");

            RuleFor(atom => atom.Y)
                .InclusiveBetween(0, 100).WithMessage("An atom's y goes from 0 to 100, as a percent of the box.");

            RuleFor(atom => atom.Charge)
                .MaximumLength(3).WithMessage("An atom's charge must be 3 characters or fewer, such as 2+.");

            RuleFor(atom => atom.Lonepairs)
                .InclusiveBetween(0, 4).When(atom => atom.Lonepairs is not null).WithMessage("An atom's lone pairs go from 0 to 4.");
        }
    }

    private sealed class BondValidator : AbstractValidator<MoleculeBond>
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
