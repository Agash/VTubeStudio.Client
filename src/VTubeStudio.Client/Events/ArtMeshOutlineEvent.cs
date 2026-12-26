using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Messages;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>The outlines of the followed ArtMeshes. Only newer versions of VTube Studio have this event.</summary>
public sealed record ArtMeshOutlineEvent : IVTubeStudioEvent<ArtMeshOutlineEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ArtMeshOutlineEvent>.EventName => "ArtMeshOutlineEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ArtMeshOutlineEvent> IVTubeStudioEvent<ArtMeshOutlineEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ArtMeshOutlineEvent;

    /// <summary>Gets a value indicating whether a model is loaded.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the size of VTube Studio's window.</summary>
    public WindowSize WindowSize { get; init; }

    /// <summary>Gets how many ArtMeshes are followed.</summary>
    public int SubscribedArtMeshCount { get; init; }

    /// <summary>Gets how many of them the model has.</summary>
    public int FoundArtMeshCount { get; init; }

    /// <summary>Gets how many of these events came before since subscribing.</summary>
    public long EventCounter { get; init; }

    /// <summary>Gets the outlines of the ArtMeshes the model has.</summary>
    public IReadOnlyList<ArtMeshOutline> ArtMeshOutlines { get; init; } = [];
}
