using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The key's own rules: a few keys at most.
/// </summary>
public sealed class KeySpecValidator : AbstractValidator<KeySpec>
{
    /// <summary>Builds the key rules.</summary>
    public KeySpecValidator()
    {
        RuleFor(key => key.Keys)
            .NotEmpty().WithMessage("A key needs its keys, such as Ctrl+S.")
            .MaximumLength(40).WithMessage("A key's keys must be 40 characters or fewer.");
    }
}
