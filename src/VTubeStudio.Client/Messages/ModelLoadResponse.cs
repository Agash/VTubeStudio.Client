using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The model is loading.</summary>
public sealed record ModelLoadResponse
{
    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;
}
