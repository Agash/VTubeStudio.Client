using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The hotkeys of a model or a Live2D item.</summary>
public sealed record HotkeysResponse
{
    /// <summary>Gets a value indicating whether the model is loaded.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the hotkeys.</summary>
    public IReadOnlyList<Hotkey> AvailableHotkeys { get; init; } = [];
}
