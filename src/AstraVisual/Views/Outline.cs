namespace AstraVisual;

/// <summary>
/// The hand drawn shape the board sketches under a component's view.
/// </summary>
public enum Outline
{
    /// <summary>A box, like a card's.</summary>
    Rectangle,

    /// <summary>An oval that fills the component's box.</summary>
    Ellipse,

    /// <summary>A diamond with its corners at the middle of each side of the component's box.</summary>
    Diamond,

    /// <summary>No outline, for a component that draws all of itself, like a sticky note.</summary>
    None,
}
