namespace AstraVisual.Sample;

/// <summary>
/// Moves electrons from one atom to another while the state plays, in order: they leave the giving atom, arrive on the
/// taking atom, and only then do both charge badges change. Ionic bonding in one action.
/// </summary>
public sealed record TransferSpec : StepActionSpec
{
    /// <summary>The id of the atom that gives, such as sodium.</summary>
    public required string From { get; init; }

    /// <summary>The id of the atom that takes, such as chlorine. It differs from the giving one.</summary>
    public required string To { get; init; }

    /// <summary>How many electrons move, from 1 to 3; without one, 1.</summary>
    public int? Electrons { get; init; }

    /// <summary>
    /// The side of the giving atom the taking atom is on; without one, right. It is not called side, since every step
    /// action's side already says where its view goes.
    /// </summary>
    public TransferSide? Toward { get; init; }
}
