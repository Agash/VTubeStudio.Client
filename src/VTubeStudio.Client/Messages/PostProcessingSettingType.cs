using System.Diagnostics.CodeAnalysis;

namespace VTubeStudio.Client.Messages;

/// <summary>The type of a setting of a visual effect.</summary>
[SuppressMessage("Naming", "CA1720", Justification = "The names are those of VTube Studio.")]
public enum PostProcessingSettingType
{
    /// <summary>A value this version of the library does not know.</summary>
    Unknown,

    /// <summary>A number.</summary>
    Float,

    /// <summary>A whole number.</summary>
    Int,

    /// <summary>On or off.</summary>
    Bool,

    /// <summary>A text.</summary>
    String,

    /// <summary>A colour.</summary>
    Color,

    /// <summary>The file name of a PNG or JPG item.</summary>
    SceneItem,
}
