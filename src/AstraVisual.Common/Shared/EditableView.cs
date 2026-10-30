using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AstraVisual.Common;

/// <summary>
/// A component view whose one text can be edited on the board, after a double-click with the select tool. A view says
/// which text with <see cref="Written"/> and how to copy the component with new text with <see cref="Rewritten"/>, and
/// draws a text box bound to <see cref="Draft"/> while <see cref="ComponentView{TSpec}.Editing"/> is on. Enter, or
/// Ctrl+Enter for a <see cref="Multiline"/> text, or clicking elsewhere keeps what was typed, and Escape leaves it. An
/// empty box keeps the old text, or takes the text away when it is <see cref="Optional"/>. A view with no text to edit
/// leaves <see cref="Written"/> null and ignores editing.
/// </summary>
/// <typeparam name="TSpec">The record of the component the view draws.</typeparam>
public abstract class EditableView<TSpec> : ComponentView<TSpec> where TSpec : ComponentSpec
{
    private bool _wasEditing;
    private bool _finished;

    /// <summary>The text box, which takes focus when editing starts.</summary>
    protected ElementReference Input { get; set; }

    /// <summary>What has been typed so far.</summary>
    protected string Draft { get; set; } = "";

    /// <summary>The text as it is on the component, or null when the view has no text to edit.</summary>
    protected virtual string? Written => null;

    /// <summary>Whether the text may be left out, so an empty box takes it away instead of keeping the old one.</summary>
    protected virtual bool Optional => false;

    /// <summary>Whether the text has lines, so Enter starts a new one and Ctrl+Enter keeps what was typed.</summary>
    protected virtual bool Multiline => false;

    /// <summary>Whether the view has a text to edit.</summary>
    protected bool Editable => Written is not null || Optional;

    /// <summary>A copy of the component with <paramref name="text"/> as its text, or without one when it is null.</summary>
    protected virtual TSpec Rewritten(string? text)
    {
        return Spec;
    }

    /// <inheritdoc/>
    protected override void OnParametersSet()
    {
        if (Editing && !_wasEditing)
        {
            Draft = Written ?? "";
            _finished = false;
        }
    }

    /// <inheritdoc/>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        var started = Editing && !_wasEditing && Editable;
        _wasEditing = Editing;

        if (started)
            await Input.FocusAsync();
    }

    /// <summary>Keeps the text on Enter, or Ctrl+Enter for lines, and leaves it on Escape.</summary>
    protected async Task KeyDown(KeyboardEventArgs key)
    {
        var keeps = key.Key == "Enter" && (!Multiline || key.CtrlKey || key.MetaKey);

        if (keeps)
            await Keep();

        if (key.Key == "Escape")
            await Leave();
    }

    /// <summary>Keeps what was typed, or the old text when the box was left empty, and ends editing.</summary>
    protected async Task Keep()
    {
        if (_finished)
            return;

        _finished = true;

        var typed = Draft.Trim();
        var text = typed.Length > 0 ? typed : Optional ? null : Written;

        if (Editable && text != Written)
            await Change(Rewritten(text));

        await FinishEditing();
    }

    /// <summary>Ends editing without keeping what was typed.</summary>
    protected async Task Leave()
    {
        _finished = true;
        await FinishEditing();
    }
}
