namespace VTubeStudio.Client.Messages;

/// <summary>What the size of a pinned item is relative to.</summary>
public enum PinSize
{
    /// <summary>The size the item has. The value, -1 to 1, is added to it.</summary>
    RelativeToCurrentItemSize,

    /// <summary>Nothing: the value is the size, 0 to 1.</summary>
    RelativeToWorld,
}
