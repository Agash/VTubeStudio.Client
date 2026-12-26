using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace VTubeStudio.Client.DependencyInjection;

/// <summary>Registers the VTube Studio client.</summary>
public static class VTubeStudioServiceCollectionExtensions
{
    /// <summary>
    /// Adds one <see cref="VTubeStudioClient"/> for the whole application. It still has to be connected and signed in.
    /// </summary>
    /// <param name="services">The services to add it to.</param>
    /// <param name="configure">Changes the options.</param>
    /// <returns>The services.</returns>
    public static IServiceCollection AddVTubeStudioClient(
        this IServiceCollection services,
        Action<VTubeStudioClientOptions>? configure = null
    )
    {
        ArgumentNullException.ThrowIfNull(services);
        OptionsBuilder<VTubeStudioClientOptions> options =
            services.AddOptions<VTubeStudioClientOptions>();
        if (configure is not null)
        {
            _ = options.Configure(configure);
        }

        services.TryAddSingleton(static provider => new VTubeStudioClient(
            provider.GetRequiredService<IOptions<VTubeStudioClientOptions>>().Value,
            provider.GetService<ILogger<VTubeStudioClient>>()
        ));
        return services;
    }
}
