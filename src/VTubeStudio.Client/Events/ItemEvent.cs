using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Messages;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Something happened to an item.</summary>
public sealed record ItemEvent : IVTubeStudioEvent<ItemEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ItemEvent>.EventName => "ItemEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ItemEvent> IVTubeStudioEvent<ItemEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ItemEvent;

    /// <summary>Gets what happened.</summary>
    public ItemEventType ItemEventType { get; init; }

    /// <summary>Gets the item's id.</summary>
    [JsonPropertyName("itemInstanceID")]
    public string ItemInstanceId { get; init; } = string.Empty;

    /// <summary>Gets the item's file name.</summary>
    public string ItemFileName { get; init; } = string.Empty;

    /// <summary>Gets where the item is.</summary>
    public ScenePoint ItemPosition { get; init; }
}
