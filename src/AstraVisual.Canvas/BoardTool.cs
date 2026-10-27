namespace AstraVisual.Canvas;

/// <summary>
/// What the pointer does on a board. The app picks a tool, usually from its own toolbar, and passes it to the board;
/// without one, the board can only be looked at. The tools that make something take a function from the app, so the
/// board can create the app's own components without knowing what they are. Each is given a fresh id the board picked.
/// </summary>
public abstract record BoardTool
{
    private BoardTool()
    {
    }

    /// <summary>Clicking selects a component, Shift adds to the selection, and dragging moves what is selected.</summary>
    public sealed record SelectTool : BoardTool;

    /// <summary>
    /// Dragging out a box creates a component in it; a click creates one at that place with its type's default size, and
    /// then the size given is null.
    /// </summary>
    /// <param name="Make">Makes the component from its id, its place, and its size.</param>
    /// <param name="Edit">Whether the new component is edited straight away, like a sticky note that starts empty.</param>
    public sealed record CreateTool(Func<string, Point, Size?, ComponentSpec> Make, bool Edit = false) : BoardTool;

    /// <summary>
    /// Dragging from one component or place to another creates a line between them. An end released over a component is
    /// anchored on it, so the line follows it when it moves.
    /// </summary>
    /// <param name="Make">Makes the line from its id and its two anchors.</param>
    public sealed record ConnectTool(Func<string, Anchor, Anchor, ComponentSpec> Make) : BoardTool;

    /// <summary>
    /// Drawing freehand creates a stroke along the pointer's path, with a pen's pressure at each point when drawn with a
    /// pen. The tool stays picked afterwards, so a person can keep drawing, as in Excalidraw.
    /// </summary>
    /// <param name="Make">Makes the stroke from its id and the points it passes through.</param>
    public sealed record DrawTool(Func<string, IReadOnlyList<StrokePoint>, ComponentSpec> Make) : BoardTool;

    /// <summary>The tool that selects and moves components.</summary>
    public static BoardTool Select { get; } = new SelectTool();

    /// <summary>
    /// A tool that creates the component <paramref name="make"/> makes in a box dragged out on the board, and with
    /// <paramref name="edit"/>, starts editing it, so a person can type into it straight away.
    /// </summary>
    public static BoardTool Create(Func<string, Point, Size?, ComponentSpec> make, bool edit = false)
    {
        return new CreateTool(make, edit);
    }

    /// <summary>A tool that creates the line <paramref name="make"/> makes between two anchors.</summary>
    public static BoardTool Connect(Func<string, Anchor, Anchor, ComponentSpec> make)
    {
        return new ConnectTool(make);
    }

    /// <summary>A tool that creates the stroke <paramref name="make"/> makes along a freehand path.</summary>
    public static BoardTool Draw(Func<string, IReadOnlyList<StrokePoint>, ComponentSpec> make)
    {
        return new DrawTool(make);
    }
}
