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

    /// <summary>The effects on this component in the step that is playing; empty when no step is, or none touch it.</summary>
    [Parameter]
    public IReadOnlyList<Effect> Effects { get; set; } = [];

    /// <summary>The step that is playing, or null when the board shows all of itself.</summary>
    [Parameter]
    public int? Step { get; set; }

    [Inject]
    private EffectCatalog EffectCatalog { get; set; } = default!;

    /// <summary>Whether <typeparamref name="TEffect"/> is on this component in the step that is playing.</summary>
    protected bool IsEffectActive<TEffect>() where TEffect : Effect
    {
        return Effects.OfType<TEffect>().Any();
    }

    /// <summary>The <typeparamref name="TEffect"/> on this component in the step that is playing, or null.</summary>
    protected TEffect? ActiveEffect<TEffect>() where TEffect : Effect
    {
        return Effects.OfType<TEffect>().FirstOrDefault();
    }

    /// <summary>
    /// Sets the parameters, then calls <see cref="IReactsToEffect{TEffect}.OnEffect"/> for each effect that just
    /// started: every effect when the step changed, since each step plays its effects afresh, and otherwise only those
    /// that weren't on before.
    /// </summary>
    public override Task SetParametersAsync(ParameterView parameters)
    {
        var before = Effects;
        var stepBefore = Step;

        parameters.SetParameterProperties(this);

        foreach (var effect in Effects.Where(effect => Step != stepBefore || !before.Contains(effect)))
            EffectCatalog.Find(effect)?.Start(effect, this);

        return base.SetParametersAsync(ParameterView.Empty);
    }
}
