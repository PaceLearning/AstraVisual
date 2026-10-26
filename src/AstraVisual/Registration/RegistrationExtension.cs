using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AstraVisual;

/// <summary>
/// Registers the components and step actions an app can put on a board.
/// </summary>
public static class RegistrationExtension
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers a type of component, found in JSON by <paramref name="name"/> and read with <paramref name="json"/>.</summary>
        /// <typeparam name="TSpec">The record the component's JSON is read into.</typeparam>
        public IServiceCollection AddComponent<TSpec>(string name, JsonTypeInfo<TSpec> json) where TSpec : ComponentSpec
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);

            services.TryAddSingleton<ComponentCatalog>();
            services.AddSingleton<ComponentRegistration>(new ComponentRegistration<TSpec> { Name = name, Json = json });

            return services;
        }

        /// <summary>Registers a type of step action, found in JSON by <paramref name="name"/> and read with <paramref name="json"/>.</summary>
        /// <typeparam name="TSpec">The record the action's JSON is read into.</typeparam>
        public IServiceCollection AddStepAction<TSpec>(string name, JsonTypeInfo<TSpec> json) where TSpec : StepActionSpec
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);

            services.TryAddSingleton<StepActionCatalog>();
            services.AddSingleton<StepActionRegistration>(new StepActionRegistration<TSpec> { Name = name, Json = json });

            return services;
        }
    }
}
