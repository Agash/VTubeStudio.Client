using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>A model that can be loaded.</summary>
public sealed record AvailableModel
{
    /// <summary>Gets a value indicating whether it is the loaded one.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets its name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets its id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the name of its <c>.vtube.json</c> file.</summary>
    public string VtsModelName { get; init; } = string.Empty;

    /// <summary>Gets the name of its icon file, empty without an icon.</summary>
    public string VtsModelIconName { get; init; } = string.Empty;
}
