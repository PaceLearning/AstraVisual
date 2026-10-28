using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The image's own rules: a web address to a picture, and a short caption.
/// </summary>
public sealed class ImageSpecValidator : AbstractValidator<ImageSpec>
{
    /// <summary>Builds the image rules.</summary>
    public ImageSpecValidator()
    {
        RuleFor(image => image.Url)
            .NotEmpty().WithMessage("An image needs a url.")
            .Must(url => url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) || url.StartsWith('/'))
            .WithMessage("An image's url must start with https://, http://, data:image/ or / for a picture the app serves.");

        RuleFor(image => image.Caption)
            .MaximumLength(80).WithMessage("An image's caption must be 80 characters or fewer.");
    }
}
