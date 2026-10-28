using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The badge's own rules: a few badges on different parts, each counting from 1 with a short text.
/// </summary>
public sealed class BadgeSpecValidator : AbstractValidator<BadgeSpec>
{
    /// <summary>Builds the badge rules.</summary>
    public BadgeSpecValidator()
    {
        RuleFor(badge => badge.Badges)
            .NotEmpty().WithMessage("A badge needs at least one badge.")
            .Must(badges => badges.Count <= 16).WithMessage("A badge can write at most 16 badges.")
            .Must(badges => badges.Select(each => each.Part).Distinct().Count() == badges.Count).WithMessage("A badge's badges need different parts; give each part one text.");

        RuleForEach(badge => badge.Badges)
            .Must(each => each.Part > 0).WithMessage("A badge's part counts from 1.")
            .Must(each => each.Text.Length is > 0 and <= 6).WithMessage("A badge's text must be 1 to 6 characters.");
    }
}
