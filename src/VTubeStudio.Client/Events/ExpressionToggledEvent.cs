using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>
/// An expression was turned on or off, however it was. Only newer versions of VTube Studio have this event.
/// </summary>
public sealed record ExpressionToggledEvent : IVTubeStudioEvent<ExpressionToggledEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<ExpressionToggledEvent>.EventName => "ExpressionToggledEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<ExpressionToggledEvent> IVTubeStudioEvent<ExpressionToggledEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.ExpressionToggledEvent;

    /// <summary>Gets the id of its model.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the name of its model.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the model is a Live2D item.</summary>
    public bool IsLive2DItem { get; init; }

    /// <summary>Gets the id of that item, empty for the main model.</summary>
    [JsonPropertyName("itemInstanceID")]
    public string ItemInstanceId { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether this only tells of a state, after loading a model or subscribing.
    /// </summary>
    public bool JustLoaded { get; init; }

    /// <summary>Gets the expression's file.</summary>
    public string ExpressionFile { get; init; } = string.Empty;

    /// <summary>Gets the expression's name, the file without <c>.exp3.json</c>.</summary>
    public string ExpressionName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is on.</summary>
    public bool Active { get; init; }
}
