using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The ArtMeshes at a position.</summary>
public sealed record ArtMeshAtPositionResponse
{
    /// <summary>Gets a value indicating whether a model is loaded.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("loadedModelID")]
    public string LoadedModelId { get; init; } = string.Empty;

    /// <summary>Gets the model's name.</summary>
    public string LoadedModelName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the model is at the position.</summary>
    public bool ModelWasHit { get; init; }

    /// <summary>Gets the position.</summary>
    public ScenePoint CheckedPosition { get; init; }

    /// <summary>Gets the size of VTube Studio's window.</summary>
    public WindowSize WindowSize { get; init; }

    /// <summary>Gets the ArtMeshes, the topmost first.</summary>
    public IReadOnlyList<ArtMeshHit> ArtMeshHits { get; init; } = [];
}
