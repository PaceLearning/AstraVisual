using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The frames action's own rules: not too many frames, each following a frame's rules.
/// </summary>
public sealed class FramesSpecValidator : AbstractValidator<FramesSpec>
{
    /// <summary>Builds the frames rules.</summary>
    public FramesSpecValidator()
    {
        RuleFor(frames => frames.Frames)
            .Must(frames => frames.Count <= 8).WithMessage("A frames action can show at most 8 frames.")
            .Must(CallFrameValidator.KeysUnique).WithMessage("A frames action's frames need different keys; give each call its own, such as f2a and f2b.");

        RuleForEach(frames => frames.Frames)
            .SetValidator(new CallFrameValidator());
    }
}
