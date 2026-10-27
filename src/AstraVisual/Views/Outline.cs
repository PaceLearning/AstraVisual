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

    /// <summary>
    /// A shape of the component type's own, sketched with the same rough hand drawn stroke as the others, from the SVG
    /// path its registration gives in <see cref="ComponentRegistration{TSpec}.OutlinePath"/>, for a component that isn't a
    /// box, an oval or a diamond, like a cell, a flask or a cloud. The path is written in a square 100 units wide and 100
    /// tall, with 0,0 at the component's top left and 100,100 at its bottom right, and is stretched to the component's
    /// size. Without a path the board sketches no outline, as with <see cref="None"/>.
    /// </summary>
    Path,
}
