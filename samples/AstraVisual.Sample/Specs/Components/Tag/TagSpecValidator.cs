using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The tag's own rules: a word or two.
/// </summary>
public sealed class TagSpecValidator : AbstractValidator<TagSpec>
{
    /// <summary>Builds the tag rules.</summary>
    public TagSpecValidator()
    {
        RuleFor(tag => tag.Text)
            .NotEmpty().WithMessage("A tag needs some text.")
            .MaximumLength(24).WithMessage("A tag's text must be 24 characters or fewer.");
    }
}
