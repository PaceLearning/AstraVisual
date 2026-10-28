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

    /// <summary>Set by the board: takes an event the view raises. Views call <see cref="Raise"/> instead.</summary>
    [Parameter]
    public EventCallback<BoardEvent> Raised { get; set; }

    /// <summary>Set by the board: takes the word that the action has finished. Views call <see cref="Done"/> instead.</summary>
    [Parameter]
    public EventCallback Finished { get; set; }

    /// <summary>
    /// Hands the board an event this action raised, such as <c>new Answered(option)</c>. The board fills in its source
    /// with this action's id and runs every handler that fits it.
    /// </summary>
    protected Task Raise(BoardEvent raised)
    {
        return Raised.InvokeAsync(raised);
    }

    /// <summary>
    /// Tells the board this action has finished, such as when its question is answered or its typing ends, so the board
    /// raises <see cref="AstraVisual.Done"/> with the action's id, if the action's registration says its view reports
    /// done.
    /// </summary>
    protected Task Done()
    {
        return Finished.InvokeAsync();
    }
}
