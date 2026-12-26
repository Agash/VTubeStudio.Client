namespace VTubeStudio.Client.Messages;

/// <summary>How a value is applied to a tracking parameter.</summary>
public enum ParameterMode
{
    /// <summary>Replaces the value. Only one plugin at a time can set a parameter.</summary>
    Set,

    /// <summary>Adds to the value. Several plugins can add to the same parameter.</summary>
    Add,
}
