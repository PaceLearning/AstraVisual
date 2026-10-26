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
}
