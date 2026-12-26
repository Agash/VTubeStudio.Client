namespace VTubeStudio.Client.Messages;

/// <summary>What the angle of a pinned item is relative to.</summary>
public enum PinAngle
{
    /// <summary>The rotation the item has. An angle of 0 keeps it.</summary>
    RelativeToCurrentItemRotation,

    /// <summary>The window. An angle of 0 is upright.</summary>
    RelativeToWorld,

    /// <summary>The rotation of the model.</summary>
    RelativeToModel,

    /// <summary>The triangle it is pinned to, so that it looks the same however the ArtMesh is bent.</summary>
    RelativeToPinPosition,
}
