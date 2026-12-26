using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Internal;

/// <summary>What a running VTube Studio sends into the local network about itself.</summary>
internal sealed record InstanceAnnouncement
{
    public bool Active { get; init; }

    public int Port { get; init; }

    [JsonPropertyName("instanceID")]
    public string InstanceId { get; init; } = string.Empty;

    public string WindowTitle { get; init; } = string.Empty;
}
