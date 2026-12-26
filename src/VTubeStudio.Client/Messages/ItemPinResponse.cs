using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The item was pinned or taken off.</summary>
public sealed record ItemPinResponse
{
    /// <summary>Gets a value indicating whether it is pinned now.</summary>
    public bool IsPinned { get; init; }

    /// <summary>Gets the item's id.</summary>
    [JsonPropertyName("itemInstanceID")]
    public string ItemInstanceId { get; init; } = string.Empty;

    /// <summary>Gets its file name.</summary>
    public string ItemFileName { get; init; } = string.Empty;
}
