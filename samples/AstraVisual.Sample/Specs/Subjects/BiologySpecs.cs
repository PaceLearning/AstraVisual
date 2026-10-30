using AstraVisual.Common;
using Microsoft.Extensions.DependencyInjection;

namespace AstraVisual.Sample;

/// <summary>
/// Registers the pieces built for teaching biology, listed in research/biology/Requests.md and research/biology/round2/Requests.md.
/// </summary>
public static class BiologySpecs
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the biology components, step actions and effects, after <c>AddSampleSpecs</c>.</summary>
        public IServiceCollection AddBiologySpecs()
        {
            // The effects the biology step actions apply.
            services.AddEffect<Unzip>();
            services.AddEffect<ShiftTo>();
            services.AddEffect<Cull>();
            services.AddEffect<ToneTo>();

            // Pictures that draw their own shape, so none has a canvas outline.
            services.AddComponent<CellSpec, CellView>("cell", BiologyJson.Default.CellSpec, CellSpec.DefaultSize, new CellSpecValidator(), outline: Outline.None, descriptor: new CellSpecDescriptor());
            services.AddComponent<CrowdSpec, CrowdView>("crowd", BiologyJson.Default.CrowdSpec, CrowdSpec.DefaultSize, new CrowdSpecValidator(), outline: Outline.None, descriptor: new CrowdSpecDescriptor());
            services.AddComponent<MembraneSpec, MembraneView>("membrane", BiologyJson.Default.MembraneSpec, MembraneSpec.DefaultSize, new MembraneSpecValidator(), outline: Outline.None, descriptor: new MembraneSpecDescriptor());
            services.AddComponent<DnaSpec, DnaView>("dna", BiologyJson.Default.DnaSpec, DnaSpec.DefaultSize, new DnaSpecValidator(), outline: Outline.None, descriptor: new DnaSpecDescriptor());
            services.AddComponent<PunnettSpec, PunnettView>("punnett", BiologyJson.Default.PunnettSpec, PunnettSpec.DefaultSize, new PunnettSpecValidator(), outline: Outline.None, descriptor: new PunnettSpecDescriptor());
            services.AddComponent<PopulationSpec, PopulationView>("population", BiologyJson.Default.PopulationSpec, PopulationSpec.DefaultSize, new PopulationSpecValidator(), outline: Outline.None, descriptor: new PopulationSpecDescriptor());
            services.AddComponent<TrendSpec, TrendView>("trend", BiologyJson.Default.TrendSpec, TrendSpec.DefaultSize, new TrendSpecValidator(), outline: Outline.None, descriptor: new TrendSpecDescriptor());

            // Step actions that apply an effect to one component.
            services.AddStepAction("unzip", BiologyJson.Default.UnzipSpec, new UnzipSpecValidator(), new ComponentReferences<UnzipSpec>(unzip => unzip.Component), new ComponentEffect<UnzipSpec>(unzip => unzip.Component, unzip => new Unzip(unzip.From ?? 1)), descriptor: new UnzipSpecDescriptor());
            services.AddStepAction("shift", BiologyJson.Default.ShiftSpec, new ShiftSpecValidator(), new ComponentReferences<ShiftSpec>(shift => shift.Component), new ComponentEffect<ShiftSpec>(shift => shift.Component, shift => new ShiftTo(shift.Counts)), descriptor: new ShiftSpecDescriptor());
            services.AddStepAction("cull", BiologyJson.Default.CullSpec, new CullSpecValidator(), new ComponentReferences<CullSpec>(cull => cull.Component), new ComponentEffect<CullSpec>(cull => cull.Component, cull => new Cull(cull.Counts)), descriptor: new CullSpecDescriptor());
            services.AddStepAction("tone", BiologyJson.Default.ToneSpec, new ToneSpecValidator(), new ComponentReferences<ToneSpec>(tone => tone.Component), new ComponentEffect<ToneSpec>(tone => tone.Component, tone => new ToneTo(tone.Value)), descriptor: new ToneSpecDescriptor());

            return services;
        }
    }
}
