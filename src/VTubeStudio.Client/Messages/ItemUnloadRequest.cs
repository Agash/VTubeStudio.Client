using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Takes items out of the scene.</summary>
public sealed record ItemUnloadRequest()
    : VTubeStudioRequest<ItemUnloadRequest, ItemUnloadResponse>(
        "ItemUnloadRequest",
        VTubeStudioJsonContext.Default.ItemUnloadRequest,
        VTubeStudioJsonContext.Default.ItemUnloadResponse
    )
{
    /// <summary>Gets a value indicating whether to unload all of them.</summary>
    public bool UnloadAllInScene { get; init; }

    /// <summary>Gets a value indicating whether to unload those this plugin has loaded.</summary>
    public bool UnloadAllLoadedByThisPlugin { get; init; }

    /// <summary>Gets a value indicating whether the lists may match items of the user and of other plugins.</summary>
    public bool AllowUnloadingItemsLoadedByUserOrOtherPlugins { get; init; }

    /// <summary>Gets the ids of the items to unload.</summary>
    [JsonPropertyName("instanceIDs")]
    public IReadOnlyList<string> InstanceIds { get; init; } = [];

    /// <summary>Gets the file names of the items to unload.</summary>
    public IReadOnlyList<string> FileNames { get; init; } = [];
}
