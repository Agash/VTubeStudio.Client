using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>An item in the scene.</summary>
public sealed record ItemInstance
{
    /// <summary>Gets its file name.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets its id, which lasts until it is unloaded.</summary>
    [JsonPropertyName("instanceID")]
    public string InstanceId { get; init; } = string.Empty;

    /// <summary>Gets its place in the order: behind the model below 0, in front of it above.</summary>
    public int Order { get; init; }

    /// <summary>Gets its kind.</summary>
    public ItemType Type { get; init; }

    /// <summary>Gets a value indicating whether it is censored.</summary>
    public bool Censored { get; init; }

    /// <summary>Gets a value indicating whether it is mirrored.</summary>
    public bool Flipped { get; init; }

    /// <summary>Gets a value indicating whether the user cannot move it.</summary>
    public bool Locked { get; init; }

    /// <summary>Gets how much its movement is smoothed, 0 to 1.</summary>
    public double Smoothing { get; init; }

    /// <summary>Gets the frames per second of its animation.</summary>
    public double Framerate { get; init; }

    /// <summary>Gets how many frames its animation has, or -1.</summary>
    public int FrameCount { get; init; }

    /// <summary>Gets the frame that shows, or -1.</summary>
    public int CurrentFrame { get; init; }

    /// <summary>Gets a value indicating whether it is pinned to the model.</summary>
    public bool PinnedToModel { get; init; }

    /// <summary>Gets the id of the model it is pinned to.</summary>
    [JsonPropertyName("pinnedModelID")]
    public string PinnedModelId { get; init; } = string.Empty;

    /// <summary>Gets the id of the ArtMesh it is pinned to.</summary>
    [JsonPropertyName("pinnedArtMeshID")]
    public string PinnedArtMeshId { get; init; } = string.Empty;

    /// <summary>Gets the name of its group.</summary>
    public string GroupName { get; init; } = string.Empty;

    /// <summary>Gets the name of the item scene it came with.</summary>
    public string SceneName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is from the Steam Workshop.</summary>
    public bool FromWorkshop { get; init; }
}
