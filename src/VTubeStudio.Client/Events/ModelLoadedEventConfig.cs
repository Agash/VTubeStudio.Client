using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures which models are told of.</summary>
public sealed record ModelLoadedEventConfig()
    : VTubeStudioEventConfig<ModelLoadedEventConfig, ModelLoadedEvent>(
        VTubeStudioJsonContext.Default.ModelLoadedEventConfig
    )
{
    /// <summary>Gets the ids of the models. None is all of them.</summary>
    [JsonPropertyName("modelID")]
    public IReadOnlyList<string> ModelIds { get; init; } = [];
}
