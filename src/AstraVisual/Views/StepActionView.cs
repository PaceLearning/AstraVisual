using Microsoft.AspNetCore.Components;

namespace AstraVisual;

/// <summary>
/// The Razor view that draws one type of step action, such as a popup beside a component. The board places it next to
/// what the action is anchored on and shows it only while the action's state plays.
/// </summary>
/// <typeparam name="TSpec">The record of the step action the view draws.</typeparam>
public abstract class StepActionView<TSpec> : ComponentBase where TSpec : StepActionSpec
{
    /// <summary>The step action to draw.</summary>
    [Parameter, EditorRequired]
    public TSpec Spec { get; set; } = default!;

    /// <summary>
    /// The name of the state this action plays in, its id or, without one, its path such as <c>states[2]</c>, which is
    /// always the one playing while the view shows.
    /// </summary>
    [Parameter, EditorRequired]
    public string State { get; set; } = "";
}
