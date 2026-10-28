using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The sticker's own rules: one emoji, or at most a few characters.
/// </summary>
public sealed class StickerSpecValidator : AbstractValidator<StickerSpec>
{
    /// <summary>Builds the sticker rules.</summary>
    public StickerSpecValidator()
    {
        RuleFor(sticker => sticker.Emoji)
            .NotEmpty().WithMessage("A sticker needs an emoji.")
            .MaximumLength(16).WithMessage("A sticker is one emoji, or at most a few characters.");
    }
}
