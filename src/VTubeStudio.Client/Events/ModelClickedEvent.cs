using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Messages;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>The user clicked the model, or anywhere in the window.</summary>
public sealed record ModelClickedEvent : IVTubeStudioEvent<ModelClickedEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ModelClickedEvent>.EventName => "ModelClickedEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ModelClickedEvent> IVTubeStudioEvent<ModelClickedEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ModelClickedEvent;

    /// <summary>Gets a value indicating whether a model is loaded.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("loadedModelID")]
    public string LoadedModelId { get; init; } = string.Empty;

    /// <summary>Gets the model's name.</summary>
    public string LoadedModelName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the model was clicked.</summary>
    public bool ModelWasClicked { get; init; }

    /// <summary>Gets the button.</summary>
    [JsonPropertyName("mouseButtonID")]
    public MouseButton MouseButton { get; init; }

    /// <summary>Gets where the click was.</summary>
    public ScenePoint ClickPosition { get; init; }

    /// <summary>Gets the size of VTube Studio's window.</summary>
    public WindowSize WindowSize { get; init; }

    /// <summary>Gets the ArtMeshes at that place, the topmost first.</summary>
    public IReadOnlyList<ArtMeshHit> ArtMeshHits { get; init; } = [];
}
