namespace VTubeStudio.Client.Messages;

/// <summary>Which place of an ArtMesh an item is pinned to.</summary>
public enum PinPlace
{
    /// <summary>A random triangle.</summary>
    Random,

    /// <summary>The triangle in the middle of the ArtMesh's list, always the same one.</summary>
    Center,

    /// <summary>The point in the request.</summary>
    Provided,
}
