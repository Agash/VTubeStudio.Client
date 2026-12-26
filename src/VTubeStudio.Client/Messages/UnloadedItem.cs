using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>An item that was unloaded.</summary>
public sealed record UnloadedItem
{
    /// <summary>Gets the id it had.</summary>
    [JsonPropertyName("instanceID")]
    public string InstanceId { get; init; } = string.Empty;

    /// <summary>Gets its file name.</summary>
    public string FileName { get; init; } = string.Empty;
}
