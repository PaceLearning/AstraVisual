using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The dna's own rules: a short sequence of the right letters for its kind, top only for DNA, and a short label.
/// </summary>
public sealed class DnaSpecValidator : AbstractValidator<DnaSpec>
{
    /// <summary>Builds the dna rules.</summary>
    public DnaSpecValidator()
    {
        RuleFor(dna => dna.Sequence)
            .NotEmpty().WithMessage("A dna needs a sequence of at least one base.")
            .MaximumLength(24).WithMessage("A dna's sequence must be 24 bases or fewer.")
            .Must((dna, sequence) => sequence.All(letter => Letters(dna.Kind).Contains(char.ToUpperInvariant(letter))))
            .WithMessage(dna => dna.Kind == DnaKind.Rna ? "An rna's sequence uses only the letters A, C, G and U." : "A dna's sequence uses only the letters A, C, G and T.");

        RuleFor(dna => dna.Show)
            .Equal(DnaShow.Both).When(dna => dna.Kind == DnaKind.Rna).WithMessage("An rna has one strand, so leave show out.");

        RuleFor(dna => dna.Label)
            .MaximumLength(40).WithMessage("A dna's label must be 40 characters or fewer.");
    }

    /// <summary>The letters a strand of <paramref name="kind"/> may use.</summary>
    public static string Letters(DnaKind kind)
    {
        return kind == DnaKind.Rna ? "ACGU" : "ACGT";
    }
}
