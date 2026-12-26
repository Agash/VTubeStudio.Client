namespace VTubeStudio.Client.Messages;

/// <summary>The items in the scene, the item files and the free places, as far as they were asked for.</summary>
public sealed record ItemListResponse
{
    /// <summary>Gets how many items are in the scene.</summary>
    public int ItemsInSceneCount { get; init; }

    /// <summary>Gets how many can be.</summary>
    public int TotalItemsAllowedCount { get; init; }

    /// <summary>
    /// Gets a value indicating whether items can be loaded. The user may have a menu open that prevents it.
    /// </summary>
    public bool CanLoadItemsRightNow { get; init; }

    /// <summary>Gets the free places in the order of the items.</summary>
    public IReadOnlyList<int> AvailableSpots { get; init; } = [];

    /// <summary>Gets the items in the scene.</summary>
    public IReadOnlyList<ItemInstance> ItemInstancesInScene { get; init; } = [];

    /// <summary>Gets the item files.</summary>
    public IReadOnlyList<ItemFile> AvailableItemFiles { get; init; } = [];
}
