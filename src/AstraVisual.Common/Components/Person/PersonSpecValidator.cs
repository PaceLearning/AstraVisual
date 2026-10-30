using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The person's own rules: a short name and a short role.
/// </summary>
public sealed class PersonSpecValidator : AbstractValidator<PersonSpec>
{
    /// <summary>Builds the person rules.</summary>
    public PersonSpecValidator()
    {
        RuleFor(person => person.Name)
            .NotEmpty().WithMessage("A person needs a name.")
            .MaximumLength(30).WithMessage("A person's name must be 30 characters or fewer.");

        RuleFor(person => person.Role)
            .MaximumLength(40).WithMessage("A person's role must be 40 characters or fewer.");
    }
}
