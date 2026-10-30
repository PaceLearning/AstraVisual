using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// The effects of a transfer: a give on the atom in from and a take on the atom in to, so the checker requires both
/// to react. The shared <see cref="ComponentEffect{TSpec}"/> applies one effect, and a transfer applies two.
/// </summary>
public sealed class TransferEffects : StepEffects<TransferSpec>
{
    /// <summary>Applies the give and the take.</summary>
    public TransferEffects()
    {
        Applies(transfer => transfer.From, transfer => new Give(transfer.Electrons ?? 1, transfer.Toward ?? TransferSide.Right));
        Applies(transfer => transfer.To, transfer => new Take(transfer.Electrons ?? 1, transfer.Toward ?? TransferSide.Right));
    }
}
