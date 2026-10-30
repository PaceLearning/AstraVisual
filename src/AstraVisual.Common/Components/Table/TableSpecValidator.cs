using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The table's own rules: a few columns, a few rows, and every row as wide as the header.
/// </summary>
public sealed class TableSpecValidator : AbstractValidator<TableSpec>
{
    /// <summary>Builds the table rules.</summary>
    public TableSpecValidator()
    {
        RuleFor(table => table.Columns)
            .NotEmpty().WithMessage("A table needs at least one column.")
            .Must(columns => columns.Count <= 6).WithMessage("A table can have at most 6 columns.");

        RuleForEach(table => table.Columns)
            .MaximumLength(30).WithMessage("A table's column name must be 30 characters or fewer.");

        RuleFor(table => table.Rows)
            .Must(rows => rows.Count <= 10).WithMessage("A table can have at most 10 rows.");

        RuleForEach(table => table.Rows)
            .Must((table, row) => row.Count == table.Columns.Count).WithMessage("Each row of a table needs one cell per column.");

        RuleForEach(table => table.Rows)
            .Must(row => row.All(cell => cell.Length <= 40)).WithMessage("A table's cell must be 40 characters or fewer.");
    }
}
