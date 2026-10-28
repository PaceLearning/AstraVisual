using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The pointer's own rules: a few pointers with short names, none before the place just outside the start.
/// </summary>
public sealed class PointerSpecValidator : AbstractValidator<PointerSpec>
{
    /// <summary>Builds the pointer rules.</summary>
    public PointerSpecValidator()
    {
        RuleFor(pointer => pointer.Pointers)
            .NotEmpty().WithMessage("A pointer needs at least one pointer.")
            .Must(pointers => pointers.Count <= 4).WithMessage("A pointer can hold at most 4 pointers.");

        RuleForEach(pointer => pointer.Pointers)
            .Must(each => each.Name.Length > 0).WithMessage("A pointer needs a name, such as lo.")
            .Must(each => each.Name.Length <= 8).WithMessage("A pointer's name must be 8 characters or fewer.")
            .Must(each => each.Index >= -1).WithMessage("A pointer's index can't be below -1, the place just before the first item.");
    }
}
