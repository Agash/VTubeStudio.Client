using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures which clicks are told of.</summary>
public sealed record ModelClickedEventConfig()
    : VTubeStudioEventConfig<ModelClickedEventConfig, ModelClickedEvent>(
        VTubeStudioJsonContext.Default.ModelClickedEventConfig
    )
{
    /// <summary>Gets a value indicating whether clicks beside the model are left out.</summary>
    public bool OnlyClicksOnModel { get; init; }
}
