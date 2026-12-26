using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The item was sorted.</summary>
public sealed record ItemSortResponse
{
    /// <summary>Gets the item's id.</summary>
    [JsonPropertyName("itemInstanceID")]
    public string ItemInstanceId { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a model is loaded.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the model has the ArtMesh asked for in front.</summary>
    public bool LoadedModelHadRequestedFrontLayer { get; init; }

    /// <summary>Gets a value indicating whether the model has the ArtMesh asked for behind.</summary>
    public bool LoadedModelHadRequestedBackLayer { get; init; }
}
