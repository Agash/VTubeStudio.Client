using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The expressions of the loaded model.</summary>
public sealed record ExpressionStateResponse
{
    /// <summary>Gets a value indicating whether a model is loaded. Everything else is empty without one.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the expressions.</summary>
    public IReadOnlyList<ExpressionInfo> Expressions { get; init; } = [];
}
