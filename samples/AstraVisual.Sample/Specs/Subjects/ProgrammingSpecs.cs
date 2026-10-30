using AstraVisual.Common;
using Microsoft.Extensions.DependencyInjection;

namespace AstraVisual.Sample;

/// <summary>
/// Registers the pieces built for teaching programming, listed in research/programming/Requests.md.
/// </summary>
public static class ProgrammingSpecs
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the programming components, step actions and effects, after <c>AddSampleSpecs</c>.</summary>
        public IServiceCollection AddProgrammingSpecs()
        {
            // The effects the programming step actions apply.
            services.AddEffect<SetValues>();
            services.AddEffect<PointAt>();
            services.AddEffect<Frames>();
            services.AddEffect<Output>();
            services.AddEffect<Revealed>();
            services.AddEffect<Tinted>();
            services.AddEffect<Badged>();

            // The state of a running program.
            services.AddComponent<VarsSpec, VarsView>("vars", ProgrammingJson.Default.VarsSpec, VarsSpec.DefaultSize, new VarsSpecValidator(), descriptor: new VarsSpecDescriptor());
            services.AddComponent<CallsSpec, CallsView>("calls", ProgrammingJson.Default.CallsSpec, CallsSpec.DefaultSize, new CallsSpecValidator(), outline: Outline.None, descriptor: new CallsSpecDescriptor());
            services.AddComponent<ChainSpec, ChainView>("chain", ProgrammingJson.Default.ChainSpec, ChainSpec.DefaultSize, new ChainSpecValidator(), outline: Outline.None, descriptor: new ChainSpecDescriptor());
            services.AddComponent<TreeSpec, TreeView>("tree", ProgrammingJson.Default.TreeSpec, TreeSpec.DefaultSize, new TreeSpecValidator(), outline: Outline.None, descriptor: new TreeSpecDescriptor());

            // Step actions that move the program along: values, pointers, the call stack and the output.
            services.AddStepAction("set", ProgrammingJson.Default.SetSpec, new SetSpecValidator(), new ComponentReferences<SetSpec>(set => set.Component), new ComponentEffect<SetSpec>(set => set.Component, set => new SetValues(set.AsValues())), descriptor: new SetSpecDescriptor());
            services.AddStepAction("pointer", ProgrammingJson.Default.PointerSpec, new PointerSpecValidator(), new ComponentReferences<PointerSpec>(pointer => pointer.Component), new ComponentEffect<PointerSpec>(pointer => pointer.Component, pointer => new PointAt(pointer.Pointers)), descriptor: new PointerSpecDescriptor());
            services.AddStepAction("frames", ProgrammingJson.Default.FramesSpec, new FramesSpecValidator(), new ComponentReferences<FramesSpec>(frames => frames.Component), new ComponentEffect<FramesSpec>(frames => frames.Component, frames => new Frames(frames.Frames)), descriptor: new FramesSpecDescriptor());
            services.AddStepAction("print", ProgrammingJson.Default.PrintSpec, new PrintSpecValidator(), new ComponentReferences<PrintSpec>(print => print.Component), new ComponentEffect<PrintSpec>(print => print.Component, print => new Output(print.Lines)), descriptor: new PrintSpecDescriptor());

            // Step actions over the parts of a structure: which are there yet, what state each is in, and a value written on each.
            services.AddStepAction("reveal", ProgrammingJson.Default.RevealSpec, new RevealSpecValidator(), new ComponentReferences<RevealSpec>(reveal => reveal.Component), new ComponentEffect<RevealSpec>(reveal => reveal.Component, reveal => new Revealed(reveal.Positions, reveal.Ghost)), descriptor: new RevealSpecDescriptor());
            services.AddStepAction("tint", ProgrammingJson.Default.TintSpec, new TintSpecValidator(), new ComponentReferences<TintSpec>(tint => tint.Component), new ComponentEffect<TintSpec>(tint => tint.Component, tint => new Tinted(tint.Positions, tint.Colour, tint.Look)), descriptor: new TintSpecDescriptor());
            services.AddStepAction("badge", ProgrammingJson.Default.BadgeSpec, new BadgeSpecValidator(), new ComponentReferences<BadgeSpec>(badge => badge.Component), new ComponentEffect<BadgeSpec>(badge => badge.Component, badge => new Badged(badge.Badges, badge.Colour)), descriptor: new BadgeSpecDescriptor());

            return services;
        }
    }
}
