using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// The references of a transfer: both the giving and the taking atom need to be on the board. The shared
/// <see cref="ComponentReferences{TSpec}"/> takes one field, and a transfer names two.
/// </summary>
public sealed class TransferReferences : SpecReferences<TransferSpec>
{
    /// <summary>Marks the from and to fields as holding component ids.</summary>
    public TransferReferences()
    {
        IdIn(transfer => transfer.From);
        IdIn(transfer => transfer.To);
    }
}
