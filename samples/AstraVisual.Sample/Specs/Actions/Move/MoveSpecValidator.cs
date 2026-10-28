using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The move's own rules: a few bends at most, and a trip that isn't too quick or too slow.
/// </summary>
public sealed class MoveSpecValidator : AbstractValidator<MoveSpec>
{
    /// <summary>Builds the move rules.</summary>
    public MoveSpecValidator()
    {
        RuleFor(move => move.Via)
            .Must(via => via is null || via.Count <= 6).WithMessage("A move can bend through at most 6 points.");

        RuleFor(move => move.Seconds)
            .InclusiveBetween(0.3, 10).When(move => move.Seconds is not null).WithMessage("A move's seconds go from 0.3 to 10.");
    }
}
