namespace AstraVisual.Sample;

/// <summary>
/// A component view that reacts to the effects most components share: it stands out, pulses, shakes, bounces, pops in,
/// blinks, is crossed out, wears a badge, glows, hides or slides to another place. The view wraps its words in an
/// <see cref="Fx"/>, which draws each of them, and reads <see cref="Emphasized"/> to change its own look while it
/// stands out. Views that react to more, like a counter counting, add those effects themselves. The view hands the
/// <see cref="Fx"/> its <see cref="ComponentView{TSpec}.Done"/> as <c>Finished</c>, so an effect that plays once, such
/// as a shake, is reported done to the board when its animation ends.
/// </summary>
/// <typeparam name="TSpec">The record of the component the view draws.</typeparam>
public abstract class EffectsView<TSpec> : EditableView<TSpec>,
    IReactsToEffect<Emphasize>, IReactsToEffect<Pulse>, IReactsToEffect<Shake>, IReactsToEffect<Bounce>, IReactsToEffect<Appear>,
    IReactsToEffect<Blink>, IReactsToEffect<Strike>, IReactsToEffect<Mark>, IReactsToEffect<Glow>, IReactsToEffect<Hidden>, IReactsToEffect<MoveTo>
    where TSpec : ComponentSpec
{
    /// <summary>
    /// Counts the effects that happen once, like a shake, as they start, so the <see cref="Fx"/> can run its animation
    /// again when the same effect starts again on a later state.
    /// </summary>
    protected int Run { get; private set; }

    /// <summary>Whether the component stands out in the state that is playing.</summary>
    protected bool Emphasized => IsEffectActive<Emphasize>();

    void IReactsToEffect<Shake>.OnEffect(Shake effect)
    {
        Run++;
    }

    void IReactsToEffect<Bounce>.OnEffect(Bounce effect)
    {
        Run++;
    }

    void IReactsToEffect<Appear>.OnEffect(Appear effect)
    {
        Run++;
    }

    void IReactsToEffect<Strike>.OnEffect(Strike effect)
    {
        Run++;
    }

    void IReactsToEffect<Mark>.OnEffect(Mark effect)
    {
        Run++;
    }

    void IReactsToEffect<MoveTo>.OnEffect(MoveTo effect)
    {
        Run++;
    }
}
