using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Messages;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>
/// The model was moved, turned or resized. Comes with every frame while it moves, and once after subscribing.
/// </summary>
public sealed record ModelMovedEvent : IVTubeStudioEvent<ModelMovedEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ModelMovedEvent>.EventName => "ModelMovedEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ModelMovedEvent> IVTubeStudioEvent<ModelMovedEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ModelMovedEvent;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets where it is, how it is turned and how large it is.</summary>
    public ModelPosition ModelPosition { get; init; } = new();
}
