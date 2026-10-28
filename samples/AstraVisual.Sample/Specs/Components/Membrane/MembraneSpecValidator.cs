using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The membrane's own rules: a few channels with short names, and a short label.
/// </summary>
public sealed class MembraneSpecValidator : AbstractValidator<MembraneSpec>
{
    /// <summary>Builds the membrane rules.</summary>
    public MembraneSpecValidator()
    {
        RuleFor(membrane => membrane.Channels)
            .Must(channels => channels is null || channels.Count <= 4).WithMessage("A membrane can have at most 4 channels.");

        RuleForEach(membrane => membrane.Channels)
            .Must(channel => channel.Label is null || channel.Label.Length <= 24).WithMessage("A membrane channel's label must be 24 characters or fewer.");

        RuleFor(membrane => membrane.Label)
            .MaximumLength(40).WithMessage("A membrane's label must be 40 characters or fewer.");
    }
}
