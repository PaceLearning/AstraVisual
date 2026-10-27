using Microsoft.AspNetCore.Components;

namespace AstraVisual;

/// <summary>
/// One type of effect the library or an app has registered, found by the effect's type.
/// </summary>
public abstract record EffectRegistration
{
    /// <summary>The record of the effect.</summary>
    public abstract Type Effect { get; }
    /// <summary>
    /// Whether the board carries out this effect by itself, because the effect implements <see cref="IBoardEffect"/>, so
    /// it lands on any component whether or not its view reacts to it.
    /// </summary>
    public virtual bool ByBoard => false;
    /// <summary>
    /// Whether the board's canvas carries out this effect by itself on any line, because the effect implements
    /// <see cref="ILineEffect"/>, so it lands on any component registered as a line whether or not its label view reacts
    /// to it.
    /// </summary>
    public virtual bool OnLines => false;
    /// <summary>Whether this effect has a check of its own that sees the component it lands on.</summary>
    public virtual bool Checks => false;
    /// <summary>Whether a component view of type <paramref name="view"/> reacts to this effect.</summary>
    public abstract bool IsSupportedBy(Type view);
    /// <summary>
    /// What is wrong with <paramref name="effect"/> landing on <paramref name="target"/>, written as a fix, such as a count
    /// past what a counter can show, or null when nothing is or the effect has no check of its own.
    /// </summary>
    public virtual string? Check(Effect effect, EffectTarget target)
    {
        return null;
    }
    /// <summary>Tells <paramref name="view"/> that <paramref name="effect"/> just started on it, when it reacts to it.</summary>
    public abstract void Start(Effect effect, IComponent view);
}

/// <summary>
/// The registration of one type of effect, which knows the effect's type, so it can check and call
/// <see cref="IReactsToEffect{TEffect}"/> without reflection.
/// </summary>
/// <typeparam name="TEffect">The record of the effect.</typeparam>
public sealed record EffectRegistration<TEffect> : EffectRegistration where TEffect : Effect
{
    /// <inheritdoc/>
    public override Type Effect => typeof(TEffect);

    /// <inheritdoc/>
    public override bool ByBoard => typeof(IBoardEffect).IsAssignableFrom(typeof(TEffect));

    /// <inheritdoc/>
    public override bool OnLines => typeof(ILineEffect).IsAssignableFrom(typeof(TEffect));

    /// <summary>
    /// The effect's own check, which sees the effect and the component it lands on and gives back what is wrong, written
    /// as a fix, or null when nothing is; without it, the effect passes wherever it can land.
    /// </summary>
    public Func<TEffect, EffectTarget, string?>? Checker { get; init; }

    /// <inheritdoc/>
    public override bool Checks => Checker is not null;

    /// <inheritdoc/>
    public override string? Check(Effect effect, EffectTarget target)
    {
        return effect is TEffect typed ? Checker?.Invoke(typed, target) : null;
    }

    /// <inheritdoc/>
    public override bool IsSupportedBy(Type view)
    {
        return typeof(IReactsToEffect<TEffect>).IsAssignableFrom(view);
    }

    /// <inheritdoc/>
    public override void Start(Effect effect, IComponent view)
    {
        if (effect is TEffect typed && view is IReactsToEffect<TEffect> reacts)
            reacts.OnEffect(typed);
    }
}
