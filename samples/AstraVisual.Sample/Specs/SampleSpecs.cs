using AstraVisual.Common;
using Microsoft.Extensions.DependencyInjection;

namespace AstraVisual.Sample;

/// <summary>
/// Registers every piece the sample puts on a board: the general pieces from <c>AstraVisual.Common</c>, then the pieces
/// built for each subject's lessons.
/// </summary>
public static class SampleSpecs
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the general pieces and the sample's subject pieces, after <c>AddAstraVisual</c>.</summary>
        public IServiceCollection AddSampleSpecs()
        {
            // The general components, step actions, effects and the answered event, registered by AstraVisual.Common.
            services.AddCommonPieces();

            // The pieces built for each subject's lessons, each registered in its own file under Specs/Subjects.
            services.AddChemistrySpecs();
            services.AddBiologySpecs();
            services.AddProgrammingSpecs();

            return services;
        }
    }
}
