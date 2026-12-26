using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks for the items in the scene, the item files and the free places.</summary>
public sealed record ItemListRequest()
    : VTubeStudioRequest<ItemListRequest, ItemListResponse>(
        "ItemListRequest",
        VTubeStudioJsonContext.Default.ItemListRequest,
        VTubeStudioJsonContext.Default.ItemListResponse
    )
{
    /// <summary>Gets a value indicating whether the answer has the free places.</summary>
    public bool IncludeAvailableSpots { get; init; }

    /// <summary>Gets a value indicating whether the answer has the items in the scene.</summary>
    public bool IncludeItemInstancesInScene { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether the answer has the item files. VTube Studio reads them from disk, which can
    /// make it stutter.
    /// </summary>
    public bool IncludeAvailableItemFiles { get; init; }

    /// <summary>Gets the file name to list only, or null.</summary>
    public string? OnlyItemsWithFileName { get; init; }

    /// <summary>Gets the id of the item to list only, or null.</summary>
    [JsonPropertyName("onlyItemsWithInstanceID")]
    public string? OnlyItemsWithInstanceId { get; init; }
}
