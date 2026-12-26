using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The result of one move.</summary>
public sealed record ItemMoveResult
{
    /// <summary>Gets the item's id.</summary>
    [JsonPropertyName("itemInstanceID")]
    public string ItemInstanceId { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it moves.</summary>
    public bool Success { get; init; }

    /// <summary>Gets why it does not.</summary>
    [JsonPropertyName("errorID")]
    public VTubeStudioErrorId ErrorId { get; init; }
}
