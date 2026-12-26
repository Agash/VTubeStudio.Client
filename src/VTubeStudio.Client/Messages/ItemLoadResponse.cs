using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The item was loaded.</summary>
public sealed record ItemLoadResponse
{
    /// <summary>Gets its id, which lasts until it is unloaded.</summary>
    [JsonPropertyName("instanceID")]
    public string InstanceId { get; init; } = string.Empty;

    /// <summary>
    /// Gets its file name. For an image of the plugin it is a new one, which loads it again until VTube Studio is
    /// closed.
    /// </summary>
    public string FileName { get; init; } = string.Empty;
}
