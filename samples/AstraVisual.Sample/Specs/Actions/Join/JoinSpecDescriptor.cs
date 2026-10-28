namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a join is for and what its fields mean.
/// </summary>
public sealed class JoinSpecDescriptor : SpecDescriptor<JoinSpec>
{
    /// <summary>Describes the join and gives an example.</summary>
    public JoinSpecDescriptor()
    {
        Describe("Brings the atoms of a dot and cross diagram together while the state plays: when the state starts the atoms stand apart with every electron on its own circle, and after a short pause they slide back to their places over the given time while the shared electrons glide into the overlaps and pair up. It lasts while the state plays; afterwards the diagram rests joined, its normal look, so nothing needs restating. Only a dotcross.");
        Field(join => join.Component, "The id of the dotcross.");
        Field(join => join.Seconds, "How long the coming together takes, in seconds, from 0.5 to 5; 1.2 when left out.");
        Example(new JoinSpec { Component = "sharing", Seconds = 1.5 });
    }
}
