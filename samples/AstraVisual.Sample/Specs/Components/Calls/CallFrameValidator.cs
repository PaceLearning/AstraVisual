using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// A frame's own rules: a short name, a few short locals, a short return value, a line from 1 to 999 and a short
/// key, shared by the calls component
/// and the frames action.
/// </summary>
public sealed class CallFrameValidator : AbstractValidator<CallFrame>
{
    /// <summary>Builds the frame rules.</summary>
    public CallFrameValidator()
    {
        RuleFor(frame => frame.Name)
            .NotEmpty().WithMessage("A frame needs the function's name.")
            .MaximumLength(24).WithMessage("A frame's name must be 24 characters or fewer.");

        RuleFor(frame => frame.Vars)
            .Must(vars => vars is null || vars.Count <= 4).WithMessage("A frame can show at most 4 locals.");

        RuleForEach(frame => frame.Vars)
            .Must(local => local.Name.Length is > 0 and <= 16).WithMessage("A frame's local needs a name of 16 characters or fewer.")
            .Must(local => local.Value.Length <= 16).WithMessage("A frame's local value must be 16 characters or fewer.");

        RuleFor(frame => frame.Returns)
            .MaximumLength(16).WithMessage("A frame's returns must be 16 characters or fewer.");

        RuleFor(frame => frame.Line)
            .Must(line => line is null or (>= 1 and <= 999)).WithMessage("A frame's line must be from 1 to 999.");

        RuleFor(frame => frame.Key)
            .Must(key => key is null || key.Length is > 0 and <= 12).WithMessage("A frame's key must be 1 to 12 characters, such as f2a.");
    }

    /// <summary>Whether no two of <paramref name="frames"/> share a key; frames without one are not compared.</summary>
    public static bool KeysUnique(IReadOnlyList<CallFrame> frames)
    {
        var keys = frames.Where(frame => frame.Key is not null).Select(frame => frame.Key).ToList();

        return keys.Distinct(StringComparer.Ordinal).Count() == keys.Count;
    }
}
