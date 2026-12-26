using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Messages;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>The outline of the loaded model. Comes 15 times a second.</summary>
public sealed record ModelOutlineEvent : IVTubeStudioEvent<ModelOutlineEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ModelOutlineEvent>.EventName => "ModelOutlineEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ModelOutlineEvent> IVTubeStudioEvent<ModelOutlineEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ModelOutlineEvent;

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the points around the model, at least three, in order.</summary>
    public IReadOnlyList<ScenePoint> ConvexHull { get; init; } = [];

    /// <summary>Gets the middle of the points.</summary>
    public ScenePoint ConvexHullCenter { get; init; }

    /// <summary>Gets the size of VTube Studio's window.</summary>
    public WindowSize WindowSize { get; init; }
}
