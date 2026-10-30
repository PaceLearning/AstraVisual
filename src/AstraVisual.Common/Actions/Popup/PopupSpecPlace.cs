namespace AstraVisual.Common;

/// <summary>
/// Puts the popup to the right of the component it is about.
/// </summary>
public sealed class PopupSpecPlace : SpecPlace<PopupSpec>
{
    /// <summary>Marks where the popup is anchored and on which side.</summary>
    public PopupSpecPlace()
    {
        Near(popup => popup.At, Side.Right);
    }
}
