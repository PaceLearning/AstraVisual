namespace AstraVisual;

/// <summary>
/// Moves the end of a line to another anchor while its state plays, such as a pointer that comes to point at another
/// node. The canvas slides the end from where it showed to the new anchor over half a second, and back when the effect
/// ends. The line's start and the points it bends or curves through stay where they are. Layout and the state's camera
/// use the new end while the effect is on. Checking refuses an anchor on a component that isn't on the board, on the
/// line itself, or on the component the line starts on. When the new anchor is a component that is hidden or not drawn,
/// the line isn't drawn either. A person can't drag a line's ends while it is retargeted, since the end it shows isn't
/// its own. It works on any line, without the line's label view reacting to it.
/// </summary>
/// <remarks>
/// An app applies it from its own step action with <c>StepEffects.Applies</c>, such as a <c>"retarget"</c> action with a
/// line id and a <c>"to"</c> anchor that applies <c>new Retarget(retarget.To)</c>. With <c>"keep"</c> on that action the
/// line keeps its new end in later states, until a later retarget on the same line replaces it.
/// </remarks>
/// <param name="To">The anchor the line's end moves to: a component id, where the line stops at that component's outline, or a place on the board.</param>
public sealed record Retarget(Anchor To) : Effect, ILineEffect;
