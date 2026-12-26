namespace VTubeStudio.Client.Messages;

/// <summary>The results of the moves.</summary>
public sealed record ItemMoveResponse
{
    /// <summary>Gets a result for each move.</summary>
    public IReadOnlyList<ItemMoveResult> MovedItems { get; init; } = [];
}
