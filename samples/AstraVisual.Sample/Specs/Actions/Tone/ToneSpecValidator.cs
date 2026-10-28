using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The tone's own rule: a value from 0 to 100.
/// </summary>
public sealed class ToneSpecValidator : AbstractValidator<ToneSpec>
{
    /// <summary>Builds the tone rules.</summary>
    public ToneSpecValidator()
    {
        RuleFor(tone => tone.Value)
            .InclusiveBetween(0, 100).WithMessage(tone => $"Give the tone on '{tone.Component}' a value from 0 (palest) to 100 (darkest); it has {tone.Value}.");
    }
}
