using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Messages;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>
/// Where the followed points of the model are. Only newer versions of VTube Studio have this event.
/// </summary>
public sealed record ArtMeshTrackingEvent : IVTubeStudioEvent<ArtMeshTrackingEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ArtMeshTrackingEvent>.EventName => "ArtMeshTrackingEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ArtMeshTrackingEvent> IVTubeStudioEvent<ArtMeshTrackingEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ArtMeshTrackingEvent;

    /// <summary>Gets a value indicating whether a model is loaded.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the size of VTube Studio's window.</summary>
    public WindowSize WindowSize { get; init; }

    /// <summary>Gets how many points are followed.</summary>
    public int SubscribedPointsCount { get; init; }

    /// <summary>Gets how many of them the model has.</summary>
    public int FoundPointsCount { get; init; }

    /// <summary>Gets how many of these events came before since subscribing.</summary>
    public long EventCounter { get; init; }

    /// <summary>Gets the points the model has.</summary>
    public IReadOnlyList<TrackedPoint> TrackingPoints { get; init; } = [];
}
