using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The cell's own rules: a few parts without repeats, each one a part that kind of cell has, and a short label.
/// </summary>
public sealed class CellSpecValidator : AbstractValidator<CellSpec>
{
    private static readonly CellPart[] PlantOnly = [CellPart.Wall, CellPart.Chloroplast];
    private static readonly CellPart[] NotInBacterium = [CellPart.Nucleus, CellPart.Nucleolus, CellPart.Er, CellPart.Golgi, CellPart.Mitochondrion, CellPart.Chloroplast, CellPart.Lysosome, CellPart.Vacuole];

    /// <summary>Builds the cell rules.</summary>
    public CellSpecValidator()
    {
        RuleFor(cell => cell.Parts)
            .NotEmpty().WithMessage("A cell needs at least one part.")
            .Must(parts => parts.Count <= 12).WithMessage("A cell can have at most 12 parts.")
            .Must(parts => parts.Distinct().Count() == parts.Count).WithMessage("A cell's parts must not repeat.");

        RuleForEach(cell => cell.Parts)
            .Must((cell, part) => cell.Kind == CellKind.Plant || !PlantOnly.Contains(part)).WithMessage("Only a plant cell has a wall or a chloroplast.")
            .Must((cell, part) => cell.Kind != CellKind.Bacterium || !NotInBacterium.Contains(part)).WithMessage("A bacterium has no nucleus, nucleolus, er, golgi, mitochondrion, chloroplast, lysosome or vacuole.")
            .Must((cell, part) => cell.Kind == CellKind.Bacterium || part != CellPart.Flagellum).WithMessage("Only a bacterium has a flagellum.");

        RuleFor(cell => cell.Label)
            .MaximumLength(40).WithMessage("A cell's label must be 40 characters or fewer.");
    }
}
