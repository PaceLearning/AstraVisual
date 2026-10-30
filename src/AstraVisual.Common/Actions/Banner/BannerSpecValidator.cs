using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The banner's own rules: a few big words.
/// </summary>
public sealed class BannerSpecValidator : AbstractValidator<BannerSpec>
{
    /// <summary>Builds the banner rules.</summary>
    public BannerSpecValidator()
    {
        RuleFor(banner => banner.Text)
            .NotEmpty().WithMessage("A banner needs some text.")
            .MaximumLength(60).WithMessage("A banner's text must be 60 characters or fewer.");
    }
}
