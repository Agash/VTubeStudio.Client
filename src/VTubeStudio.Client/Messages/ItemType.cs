namespace VTubeStudio.Client.Messages;

/// <summary>The kind of an item.</summary>
public enum ItemType
{
    /// <summary>A value this version of the library does not know.</summary>
    Unknown,

    /// <summary>A PNG image.</summary>
    Png,

    /// <summary>A JPG image.</summary>
    Jpg,

    /// <summary>An animated GIF.</summary>
    Gif,

    /// <summary>A folder with the frames of an animation.</summary>
    AnimationFolder,

    /// <summary>A Live2D model.</summary>
    Live2D,
}
