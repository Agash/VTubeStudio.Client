using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>The user changed the settings of the loaded model.</summary>
public sealed record ModelConfigChangedEvent : IVTubeStudioEvent<ModelConfigChangedEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ModelConfigChangedEvent>.EventName => "ModelConfigChangedEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ModelConfigChangedEvent> IVTubeStudioEvent<ModelConfigChangedEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ModelConfigChangedEvent;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether hotkeys were changed.</summary>
    public bool HotkeyConfigChanged { get; init; }
}
