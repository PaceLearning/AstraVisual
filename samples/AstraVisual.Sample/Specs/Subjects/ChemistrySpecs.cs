using AstraVisual.Common;
using Microsoft.Extensions.DependencyInjection;

namespace AstraVisual.Sample;

/// <summary>
/// Registers the pieces built for teaching chemistry, listed in research/chemistry/Requests.md.
/// </summary>
public static class ChemistrySpecs
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the chemistry components, step actions and effects, after <c>AddSampleSpecs</c>.</summary>
        public IServiceCollection AddChemistrySpecs()
        {
            // The effects the chemistry step actions apply.
            services.AddEffect<Balance>();
            services.AddEffect<Heat>();
            services.AddEffect<Catalyse>();
            services.AddEffect<Give>();
            services.AddEffect<Take>();
            services.AddEffect<Join>();

            // The symbol picture, the particle picture and the energy picture.
            services.AddComponent<EquationSpec, EquationView>("equation", ChemistryJson.Default.EquationSpec, EquationSpec.DefaultSize, new EquationSpecValidator(), outline: Outline.None, descriptor: new EquationSpecDescriptor());
            services.AddComponent<MoleculeSpec, MoleculeView>("molecule", ChemistryJson.Default.MoleculeSpec, MoleculeSpec.DefaultSize, new MoleculeSpecValidator(), outline: Outline.None, descriptor: new MoleculeSpecDescriptor());
            services.AddComponent<AtomSpec, AtomView>("atom", ChemistryJson.Default.AtomSpec, AtomSpec.DefaultSize, new AtomSpecValidator(), outline: Outline.None, descriptor: new AtomSpecDescriptor());
            services.AddComponent<ParticlesSpec, ParticlesView>("particles", ChemistryJson.Default.ParticlesSpec, ParticlesSpec.DefaultSize, new ParticlesSpecValidator(), descriptor: new ParticlesSpecDescriptor());
            services.AddComponent<ProfileSpec, ProfileView>("profile", ChemistryJson.Default.ProfileSpec, ProfileSpec.DefaultSize, new ProfileSpecValidator(), outline: Outline.None, descriptor: new ProfileSpecDescriptor());

            // The bonding pictures, from round two: shared pairs and a giant ionic structure.
            services.AddComponent<DotcrossSpec, DotcrossView>("dotcross", ChemistryJson.Default.DotcrossSpec, DotcrossSpec.DefaultSize, new DotcrossSpecValidator(), outline: Outline.None, descriptor: new DotcrossSpecDescriptor());
            services.AddComponent<LatticeSpec, LatticeView>("lattice", ChemistryJson.Default.LatticeSpec, LatticeSpec.DefaultSize, new LatticeSpecValidator(), outline: Outline.None, descriptor: new LatticeSpecDescriptor());

            // Step actions that apply an effect to one component.
            services.AddStepAction("balance", ChemistryJson.Default.BalanceSpec, new BalanceSpecValidator(), new ComponentReferences<BalanceSpec>(balance => balance.Component), new ComponentEffect<BalanceSpec>(balance => balance.Component, balance => new Balance(balance.Coefficients)), descriptor: new BalanceSpecDescriptor());
            services.AddStepAction("heat", ChemistryJson.Default.HeatSpec, new HeatSpecValidator(), new ComponentReferences<HeatSpec>(heat => heat.Component), new ComponentEffect<HeatSpec>(heat => heat.Component, heat => new Heat(heat.Level, heat.State)), descriptor: new HeatSpecDescriptor());
            services.AddStepAction("catalyse", ChemistryJson.Default.CatalyseSpec, new CatalyseSpecValidator(), new ComponentReferences<CatalyseSpec>(catalyse => catalyse.Component), new ComponentEffect<CatalyseSpec>(catalyse => catalyse.Component, catalyse => new Catalyse(catalyse.To ?? 50)), descriptor: new CatalyseSpecDescriptor());

            services.AddStepAction("join", ChemistryJson.Default.JoinSpec, new JoinSpecValidator(), new ComponentReferences<JoinSpec>(join => join.Component), new ComponentEffect<JoinSpec>(join => join.Component, join => new Join(join.Seconds ?? 1.2)), descriptor: new JoinSpecDescriptor());

            // A step action that applies one effect to each of two atoms.
            services.AddStepAction("transfer", ChemistryJson.Default.TransferSpec, new TransferSpecValidator(), new TransferReferences(), new TransferEffects(), descriptor: new TransferSpecDescriptor());

            return services;
        }
    }
}
