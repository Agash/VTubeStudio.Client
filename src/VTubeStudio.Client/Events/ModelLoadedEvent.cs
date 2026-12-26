using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>A model was loaded or unloaded.</summary>
public sealed record ModelLoadedEvent : IVTubeStudioEvent<ModelLoadedEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ModelLoadedEvent>.EventName => "ModelLoadedEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ModelLoadedEvent> IVTubeStudioEvent<ModelLoadedEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ModelLoadedEvent;

    /// <summary>Gets a value indicating whether it was loaded or unloaded.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;
}
