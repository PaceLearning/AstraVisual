using FluentValidation;

namespace AstraVisual.Common;

/// <summary>
/// The frame's own rules: a short name, if any.
/// </summary>
public sealed class FrameSpecValidator : AbstractValidator<FrameSpec>
{
    /// <summary>Builds the frame rules.</summary>
    public FrameSpecValidator()
    {
        RuleFor(frame => frame.Label)
            .MaximumLength(40).WithMessage("A frame's label must be 40 characters or fewer.");
    }
}
