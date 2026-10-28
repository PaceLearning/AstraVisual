namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a transfer is for and what its fields mean.
/// </summary>
public sealed class TransferSpecDescriptor : SpecDescriptor<TransferSpec>
{
    /// <summary>Describes the transfer and gives an example.</summary>
    public TransferSpecDescriptor()
    {
        Describe("Moves electrons from one atom to another while the state plays, in order, for ionic bonding: for 0.7 s the giving atom's outer electrons slide off toward the side the taking atom is on and fade, then for 0.6 s they slide onto the taking atom's outer shell from the opposite side while its other electrons make room, and only then do both charge badges change. Arrived electrons are drawn with the other mark from the taking atom's own (a cross among dots, a dot among crosses), so give one of the two atoms cross true. Both atoms keep the result after the state, until a count or another transfer reaches them; playing the same state again starts from what the atoms had before it. Two transfers from one atom in one state (calcium to two chlorines) give the sum. Only between two atoms. The electrons do not fly the whole gap: they leave toward the side in toward and arrive from the other way, which reads as one trip when the atoms sit that way round.");
        Field(transfer => transfer.From, "The id of the atom that gives.");
        Field(transfer => transfer.To, "The id of the atom that takes. Must differ from from.");
        Field(transfer => transfer.Electrons, "How many electrons move, from 1 to 3; 1 when left out.");
        Field(transfer => transfer.Toward, "The side of the giving atom the taking atom is on: right, left, above or below; right when left out. It only sets the way the electrons leave and arrive from.");
        Example(new TransferSpec { From = "sodium", To = "chlorine", Electrons = 1, Toward = TransferSide.Right });
    }
}
