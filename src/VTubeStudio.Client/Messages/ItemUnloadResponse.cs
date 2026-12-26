namespace VTubeStudio.Client.Messages;

/// <summary>The items were unloaded.</summary>
public sealed record ItemUnloadResponse
{
    /// <summary>Gets the items.</summary>
    public IReadOnlyList<UnloadedItem> UnloadedItems { get; init; } = [];
}
