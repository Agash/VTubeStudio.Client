using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>
/// Puts an item between the layers of the model. A Live2D item can be split, with a part of it in front and a part
/// behind.
/// </summary>
public sealed record ItemSortRequest()
    : VTubeStudioRequest<ItemSortRequest, ItemSortResponse>(
        "ItemSortRequest",
        VTubeStudioJsonContext.Default.ItemSortRequest,
        VTubeStudioJsonContext.Default.ItemSortResponse
    )
{
    /// <summary>Gets the item's id.</summary>
    [JsonPropertyName("itemInstanceID")]
    public required string ItemInstanceId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the item, or the front part of a split one, is between the layers.
    /// </summary>
    public bool FrontOn { get; init; }

    /// <summary>Gets a value indicating whether the back part of a Live2D item is between the layers.</summary>
    public bool BackOn { get; init; }

    /// <summary>Gets the id of the ArtMesh of a Live2D item to split it at, or null to keep that.</summary>
    public string? SplitAt { get; init; }

    /// <summary>Gets where the item, or its front part, goes, or null to keep that.</summary>
    [JsonIgnore]
    public ItemLayer? Front { get; init; }

    /// <summary>Gets where the back part goes, or null to keep that. It cannot go in front of the model.</summary>
    [JsonIgnore]
    public ItemLayer? Back { get; init; }

    [JsonInclude]
    internal string SetSplitPoint => SplitAt is null ? "Unchanged" : ItemLayer.ArtMesh;

    [JsonInclude]
    internal string SetFrontOrder => Front?.Kind ?? "Unchanged";

    [JsonInclude]
    internal string SetBackOrder => Back?.Kind ?? "Unchanged";

    [JsonInclude]
    internal string? WithinModelOrderFront => Front?.Value;

    [JsonInclude]
    internal string? WithinModelOrderBack => Back?.Value;
}
