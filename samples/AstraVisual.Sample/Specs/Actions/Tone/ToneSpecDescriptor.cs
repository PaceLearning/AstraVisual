namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a tone is for and what its fields mean.
/// </summary>
public sealed class ToneSpecDescriptor : SpecDescriptor<ToneSpec>
{
    /// <summary>Describes the tone and gives an example.</summary>
    public ToneSpecDescriptor()
    {
        Describe("Darkens or lightens the ground of a population while the state plays, over about a second and a half: soot on bark, dark or pale sand, murky water. The ground's texture darkens with it and bark's pale lichen fades as it darkens. When the state ends the ground goes back to the population's own tone, so restate the tone on every later state that should keep it. Only a population that has a ground; on one without, nothing shows.");
        Field(tone => tone.Component, "The id of the population whose ground changes.");
        Field(tone => tone.Value, "How dark the ground is, from 0 the palest to 100 the darkest, such as 85 for sooty bark.");
        Example(new ToneSpec { Component = "moths", Value = 85 });
    }
}
