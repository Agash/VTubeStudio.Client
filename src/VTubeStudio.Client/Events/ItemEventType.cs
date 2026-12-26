namespace VTubeStudio.Client.Events;

/// <summary>What happened to an item.</summary>
public enum ItemEventType
{
    /// <summary>A value this version of the library does not know.</summary>
    Unknown,

    /// <summary>It came into the scene.</summary>
    Added,

    /// <summary>It left the scene.</summary>
    Removed,

    /// <summary>The user dropped it on the model, and it is pinned now.</summary>
    DroppedPinned,

    /// <summary>The user dropped it beside the model, and it is not pinned now.</summary>
    DroppedUnpinned,

    /// <summary>The user clicked it.</summary>
    Clicked,

    /// <summary>It was locked.</summary>
    Locked,

    /// <summary>It was unlocked.</summary>
    Unlocked,
}
