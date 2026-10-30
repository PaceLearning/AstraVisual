using AstraVisual.Canvas;

namespace AstraVisual.Common;

/// <summary>
/// One tool a player offers on a board that says it is drawable: the name on its button and the tool the board is
/// given when it is picked. What the tool makes is the app's, as in <see cref="BoardTool"/>.
/// </summary>
/// <param name="Name">The name on the toolbar's button, such as Pen.</param>
/// <param name="Tool">The tool the board gets while the button is on.</param>
public sealed record PlayerTool(string Name, BoardTool Tool);
