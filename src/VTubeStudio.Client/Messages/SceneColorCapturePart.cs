namespace VTubeStudio.Client.Messages;

/// <summary>The average colour of a part of the screen or window.</summary>
public sealed record SceneColorCapturePart
{
    /// <summary>Gets a value indicating whether the user has turned the part on.</summary>
    public bool Active { get; init; }

    /// <summary>Gets the red, 0 to 255.</summary>
    public int ColorR { get; init; }

    /// <summary>Gets the green, 0 to 255.</summary>
    public int ColorG { get; init; }

    /// <summary>Gets the blue, 0 to 255.</summary>
    public int ColorB { get; init; }
}
