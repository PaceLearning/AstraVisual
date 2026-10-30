namespace AstraVisual.Common;

/// <summary>
/// Shows everything a program has printed so far under a window's words while its state plays. Lines the window already
/// showed in the state before appear at once and the rest are typed out one after another.
/// </summary>
/// <param name="Lines">Every line printed so far, in order.</param>
public sealed record Output(IReadOnlyList<string> Lines) : Effect;
