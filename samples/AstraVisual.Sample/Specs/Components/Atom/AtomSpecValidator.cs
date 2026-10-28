using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The atom's own rules: a real looking symbol, one of the first twenty elements, and counts the shells can hold.
/// </summary>
public sealed class AtomSpecValidator : AbstractValidator<AtomSpec>
{
    /// <summary>Builds the atom rules.</summary>
    public AtomSpecValidator()
    {
        RuleFor(atom => atom.Element)
            .Matches("^[A-Z][a-z]?$").WithMessage(atom => $"The element '{atom.Element}' needs to be a symbol: a capital letter with an optional lowercase one, such as Na.");

        RuleFor(atom => atom.Protons)
            .InclusiveBetween(1, 20).WithMessage("An atom's protons go from 1 to 20, the elements whose shells fill 2, 8, 8, 2.");

        RuleFor(atom => atom.Neutrons)
            .InclusiveBetween(0, 30).When(atom => atom.Neutrons is not null).WithMessage("An atom's neutrons go from 0 to 30.");

        RuleFor(atom => atom.Electrons)
            .InclusiveBetween(0, 20).When(atom => atom.Electrons is not null).WithMessage("An atom's electrons go from 0 to 20.");

        RuleFor(atom => atom.Label)
            .MaximumLength(40).WithMessage("An atom's label must be 40 characters or fewer.");
    }
}
