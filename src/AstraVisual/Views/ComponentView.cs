using Microsoft.AspNetCore.Components;

namespace AstraVisual;

/// <summary>
/// The Razor view that draws one type of component's words. The board places it in a box at the component's place and
/// size and draws the outline under it, so a view only draws what goes inside.
/// </summary>
/// <typeparam name="TSpec">The record of the component the view draws.</typeparam>
public abstract class ComponentView<TSpec> : ComponentBase where TSpec : ComponentSpec
{
    /// <summary>The component to draw.</summary>
    [Parameter, EditorRequired]
    public TSpec Spec { get; set; } = default!;

    /// <summary>The effects on this component in the state that is playing; empty when no state is, or none touch it.</summary>
    [Parameter]
    public IReadOnlyList<Effect> Effects { get; set; } = [];

    /// <summary>
    /// The effects in <see cref="Effects"/> that were kept from an earlier state by an action with <c>"keep"</c>, or that
    /// a parent state applied when it was entered with an earlier child, since a parent's effects last across its
    /// children. When the state changes, a kept effect that was already on stays as it is instead of starting again.
    /// </summary>
    [Parameter]
    public IReadOnlyList<Effect> KeptEffects { get; set; } = [];

    /// <summary>
    /// The name of the state that is playing, its id or, without one, its path such as <c>states[2]</c>, or null when
    /// the board shows all of itself.
    /// </summary>
    [Parameter]
    public string? State { get; set; }

    /// <summary>
    /// How many states the board has entered along its path, counting the one playing, or 0 when the board shows all of
    /// itself. It goes up each time a state is entered, the same one again included, so a view can tell a state entered
    /// again, whose effects start afresh, from one still playing.
    /// </summary>
    [Parameter]
    public int Visit { get; set; }

    /// <summary>
    /// Whether the board shows the state playing as it was left, as Back does, so the effects on this component are
    /// already over or under way and none of them starts again. It turns false once anything happens in the state, so
    /// an effect a handler starts then starts as usual.
    /// </summary>
    [Parameter]
    public bool Settled { get; set; }

    /// <summary>Set by the board: takes an event the view raises. Views call <see cref="Raise"/> instead.</summary>
    [Parameter]
    public EventCallback<BoardEvent> Raised { get; set; }

    /// <summary>Set by the board: takes an effect whose animation ended. Views call <see cref="Done"/> instead.</summary>
    [Parameter]
    public EventCallback<Effect> Finished { get; set; }

    /// <summary>
    /// Whether a person is editing this component, after double-clicking it with the select tool. A view that can be
    /// edited shows its fields as inputs while this is on, hands back the changed component with <see cref="Change"/>,
    /// and ends with <see cref="FinishEditing"/>; a view that can't be edited ignores it.
    /// </summary>
    [Parameter]
    public bool Editing { get; set; }

    /// <summary>Set by the board: takes the changed component. Views call <see cref="Change"/> instead.</summary>
    [Parameter]
    public EventCallback<ComponentSpec> Changed { get; set; }

    /// <summary>Set by the board: ends editing. Views call <see cref="FinishEditing"/> instead.</summary>
    [Parameter]
    public EventCallback EditingDone { get; set; }

    [Inject]
    private EffectCatalog EffectCatalog { get; set; } = default!;

    /// <summary>Hands the board a changed copy of this component, such as <c>Spec with { Label = typed }</c>.</summary>
    protected Task Change(TSpec spec)
    {
        return Changed.InvokeAsync(spec);
    }

    /// <summary>Ends editing this component.</summary>
    protected Task FinishEditing()
    {
        return EditingDone.InvokeAsync();
    }

    /// <summary>
    /// Hands the board an event this component raised, such as <c>new Answered(option)</c>. The board fills in its source
    /// with this component's id and runs every handler that fits it.
    /// </summary>
    protected Task Raise(BoardEvent raised)
    {
        return Raised.InvokeAsync(raised);
    }

    /// <summary>
    /// Tells the board that <paramref name="effect"/>, one of <see cref="Effects"/>, has finished playing on this
    /// component, such as when its animation ends, so the board raises <see cref="AstraVisual.Done"/> for the action that
    /// applied it, if that action's registration says its views report done.
    /// </summary>
    protected Task Done(Effect effect)
    {
        return Finished.InvokeAsync(effect);
    }

    /// <summary>Whether <typeparamref name="TEffect"/> is on this component in the state that is playing.</summary>
    protected bool IsEffectActive<TEffect>() where TEffect : Effect
    {
        return Effects.OfType<TEffect>().Any();
    }

    /// <summary>The <typeparamref name="TEffect"/> on this component in the state that is playing, or null.</summary>
    protected TEffect? ActiveEffect<TEffect>() where TEffect : Effect
    {
        return Effects.OfType<TEffect>().FirstOrDefault();
    }

    /// <summary>
    /// Sets the parameters, then calls <see cref="IReactsToEffect{TEffect}.OnEffect"/> for each effect that just
    /// started: those that weren't on before, and when a state was entered, every effect the state applies itself,
    /// since each state plays its own effects afresh, even one entered again. A kept effect carried over from an earlier
    /// state, equal by value to one that was on, doesn't start again, and while the state is <see cref="Settled"/> none
    /// does.
    /// </summary>
    public override Task SetParametersAsync(ParameterView parameters)
    {
        var before = Effects;
        var visitBefore = Visit;

        parameters.SetParameterProperties(this);

        foreach (var effect in Effects.Where(effect => !Settled && (!before.Contains(effect) || (Visit != visitBefore && !KeptEffects.Contains(effect)))))
            EffectCatalog.Find(effect)?.Start(effect, this);

        return base.SetParametersAsync(ParameterView.Empty);
    }
}
