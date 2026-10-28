using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The set's own rules: at least one value, not too many, each short and with a name.
/// </summary>
public sealed class SetSpecValidator : AbstractValidator<SetSpec>
{
    /// <summary>Builds the set rules.</summary>
    public SetSpecValidator()
    {
        RuleFor(set => set.Values)
            .NotEmpty().WithMessage("A set needs at least one value.")
            .Must(values => values.Count <= 16).WithMessage("A set can give at most 16 values.");

        RuleForEach(set => set.Values)
            .Must(value => value.Name.Length > 0).WithMessage("A set's value needs a name: the variable, the index under the cell, or the tree position.")
            .Must(value => value.Value.Length <= 24).WithMessage("A set's value must be 24 characters or fewer.");
    }
}
