using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The transfer's own rules: one to three electrons, between two different atoms.
/// </summary>
public sealed class TransferSpecValidator : AbstractValidator<TransferSpec>
{
    /// <summary>Builds the transfer rules.</summary>
    public TransferSpecValidator()
    {
        RuleFor(transfer => transfer.Electrons)
            .InclusiveBetween(1, 3).When(transfer => transfer.Electrons is not null).WithMessage("A transfer moves from 1 to 3 electrons; for more, use two transfers or a count.");

        RuleFor(transfer => transfer.To)
            .NotEqual(transfer => transfer.From).WithMessage("A transfer's to needs to be a different atom from its from.");
    }
}
