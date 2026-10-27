namespace AstraVisual;

/// <summary>
/// Says that a component's view knows how to react to <typeparamref name="TEffect"/>. A board that applies an effect to
/// a component whose view doesn't implement this for it fails checking. While the effect is on, the view finds it in
/// <see cref="ComponentView{TSpec}.Effects"/>.
/// </summary>
/// <typeparam name="TEffect">The effect the view reacts to.</typeparam>
public interface IReactsToEffect<TEffect> where TEffect : Effect
{
    /// <summary>
    /// Called once when <paramref name="effect"/> starts on this component, for something that happens once, like
    /// starting an animation. A view that only changes its look while the effect is on doesn't need it.
    /// </summary>
    void OnEffect(TEffect effect)
    {
    }
}
