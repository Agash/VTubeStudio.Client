using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The Live2D parameters of the loaded model.</summary>
public sealed record Live2DParameterListResponse
{
    /// <summary>Gets a value indicating whether a model is loaded. Everything else is empty without one.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the parameters.</summary>
    public IReadOnlyList<ParameterInfo> Parameters { get; init; } = [];
}
