namespace AstraVisual.Common;

/// <summary>
/// Fills a component's bar to a value, from 0 to 100, while its state plays, for a progress bar.
/// </summary>
/// <param name="Value">How full the bar is, from 0 to 100.</param>
public sealed record FillTo(double Value) : Effect;
