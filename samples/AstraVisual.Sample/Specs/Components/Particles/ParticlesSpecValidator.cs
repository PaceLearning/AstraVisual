using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The particles' own rules: enough particles to look like matter but not too many to draw, a share that is a percent,
/// and a short label.
/// </summary>
public sealed class ParticlesSpecValidator : AbstractValidator<ParticlesSpec>
{
    /// <summary>Builds the particles rules.</summary>
    public ParticlesSpecValidator()
    {
        RuleFor(particles => particles.Count)
            .InclusiveBetween(4, 60).WithMessage("A box of particles holds from 4 to 60 particles.");

        RuleFor(particles => particles.Share)
            .InclusiveBetween(0, 100).When(particles => particles.Share is not null).WithMessage("A box of particles' share goes from 0 to 100, as a percent.");

        RuleFor(particles => particles.Label)
            .MaximumLength(40).WithMessage("A box of particles' label must be 40 characters or fewer.");
    }
}
