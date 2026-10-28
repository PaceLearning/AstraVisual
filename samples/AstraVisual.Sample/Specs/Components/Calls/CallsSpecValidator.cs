using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The call stack's own rules: a few frames, each following a frame's rules, and a short label.
/// </summary>
public sealed class CallsSpecValidator : AbstractValidator<CallsSpec>
{
    /// <summary>Builds the call stack rules.</summary>
    public CallsSpecValidator()
    {
        RuleFor(calls => calls.Frames)
            .Must(frames => frames is null || frames.Count <= 8).WithMessage("A call stack can have at most 8 frames.")
            .Must(frames => frames is null || CallFrameValidator.KeysUnique(frames)).WithMessage("A call stack's frames need different keys; give each call its own, such as f2a and f2b.");

        RuleForEach(calls => calls.Frames)
            .SetValidator(new CallFrameValidator());

        RuleFor(calls => calls.Label)
            .MaximumLength(40).WithMessage("A call stack's label must be 40 characters or fewer.");
    }
}
