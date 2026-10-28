using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The vars table's own rules: a few variables with short, unique names and short values and types, and a short label.
/// </summary>
public sealed class VarsSpecValidator : AbstractValidator<VarsSpec>
{
    /// <summary>Builds the vars rules.</summary>
    public VarsSpecValidator()
    {
        RuleFor(vars => vars.Items)
            .NotEmpty().WithMessage("A vars table needs at least one variable.")
            .Must(items => items.Count <= 10).WithMessage("A vars table can have at most 10 variables.")
            .Must(items => items.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count() == items.Count).WithMessage("A vars table's variables need different names.");

        RuleForEach(vars => vars.Items)
            .Must(item => item.Name.Length > 0).WithMessage("A variable needs a name.")
            .Must(item => item.Name.Length <= 16).WithMessage("A variable's name must be 16 characters or fewer.")
            .Must(item => item.Value.Length <= 24).WithMessage("A variable's value must be 24 characters or fewer.")
            .Must(item => item.Type is null || item.Type.Length <= 12).WithMessage("A variable's type must be 12 characters or fewer.");

        RuleFor(vars => vars.Label)
            .MaximumLength(40).WithMessage("A vars table's label must be 40 characters or fewer.");
    }
}
