using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Moves, turns and resizes items.</summary>
public sealed record ItemMoveRequest()
    : VTubeStudioRequest<ItemMoveRequest, ItemMoveResponse>(
        "ItemMoveRequest",
        VTubeStudioJsonContext.Default.ItemMoveRequest,
        VTubeStudioJsonContext.Default.ItemMoveResponse
    )
{
    /// <summary>Gets the moves, up to 64.</summary>
    public required IReadOnlyList<ItemMove> ItemsToMove { get; init; }
}
