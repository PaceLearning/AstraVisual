namespace AstraVisual;

/// <summary>
/// Draws a line dashed while its state plays, such as a weak or a not yet made link. Its arrowheads stay solid. It works
/// on any line, without the line's label view reacting to it.
/// </summary>
/// <remarks>
/// An app applies it from its own step action with <c>StepEffects.Applies</c>, such as a <c>"dash"</c> action that
/// applies <c>new Dashed()</c> to its lines. With <c>"keep"</c> on that action the line stays dashed in later states, and
/// an action that applies <c>new Dashed(false)</c> replaces the kept effect, drawing it solid again. A line whose
/// registration marks a field with <c>SpecLine.Dash</c> is dashed by that field, and this effect wins over it while on.
/// </remarks>
/// <param name="Dashes">
/// Whether the line is dashed. False draws it solid, which ends a <see cref="Dashed"/> kept from an earlier state or
/// makes a line its own field dashes solid for a state.
/// </param>
public sealed record Dashed(bool Dashes = true) : Effect, ILineEffect;
