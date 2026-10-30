namespace AstraVisual.Common;

/// <summary>
/// Counts a component's number up or down to a value when its state starts, for a counter.
/// </summary>
/// <param name="Value">The number to count to.</param>
public sealed record CountTo(double Value) : Effect;
