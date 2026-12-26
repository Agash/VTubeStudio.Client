using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The tracking parameters, which the parameters of models follow.</summary>
public sealed record InputParameterListResponse
{
    /// <summary>Gets a value indicating whether a model is loaded.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the parameters that plugins have created.</summary>
    public IReadOnlyList<ParameterInfo> CustomParameters { get; init; } = [];

    /// <summary>Gets the parameters VTube Studio has itself.</summary>
    public IReadOnlyList<ParameterInfo> DefaultParameters { get; init; } = [];
}
