using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The database's own rules: a short name, and an even shorter line under it.
/// </summary>
public sealed class DatabaseSpecValidator : AbstractValidator<DatabaseSpec>
{
    /// <summary>Builds the database rules.</summary>
    public DatabaseSpecValidator()
    {
        RuleFor(database => database.Label)
            .NotEmpty().WithMessage("A database needs a label.")
            .MaximumLength(30).WithMessage("A database's label must be 30 characters or fewer.");

        RuleFor(database => database.Detail)
            .MaximumLength(60).WithMessage("A database's detail must be 60 characters or fewer.");
    }
}
