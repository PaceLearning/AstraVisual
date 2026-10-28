namespace AstraVisual.Sample;

/// <summary>
/// Sets the whole call stack a calls component shows while its step plays, bottom frame first. The view works out
/// which frames were pushed and popped since what it last showed and animates them.
/// </summary>
/// <param name="Stack">The frames as they are during the step, the first call first.</param>
public sealed record Frames(IReadOnlyList<CallFrame> Stack) : Effect;
