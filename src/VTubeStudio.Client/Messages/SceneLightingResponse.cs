namespace VTubeStudio.Client.Messages;

/// <summary>The scene lighting. All colours are white while it is off.</summary>
public sealed record SceneLightingResponse
{
    /// <summary>Gets a value indicating whether it is on.</summary>
    public bool Active { get; init; }

    /// <summary>Gets a value indicating whether it tints the items too.</summary>
    public bool ItemsIncluded { get; init; }

    /// <summary>Gets a value indicating whether it follows a window; otherwise it follows a screen.</summary>
    public bool IsWindowCapture { get; init; }

    /// <summary>Gets the brightness the user set, 0 to 100.</summary>
    public int BaseBrightness { get; init; }

    /// <summary>Gets the colour boost the user set, 0 to 100.</summary>
    public int ColorBoost { get; init; }

    /// <summary>Gets the smoothing the user set, 0 to 60.</summary>
    public int Smoothing { get; init; }

    /// <summary>Gets the red the model is tinted with, 0 to 459.</summary>
    public int ColorOverlayR { get; init; }

    /// <summary>Gets the green the model is tinted with, 0 to 459.</summary>
    public int ColorOverlayG { get; init; }

    /// <summary>Gets the blue the model is tinted with, 0 to 459.</summary>
    public int ColorOverlayB { get; init; }

    /// <summary>Gets the average red of the active parts, 0 to 255.</summary>
    public int ColorAvgR { get; init; }

    /// <summary>Gets the average green of the active parts, 0 to 255.</summary>
    public int ColorAvgG { get; init; }

    /// <summary>Gets the average blue of the active parts, 0 to 255.</summary>
    public int ColorAvgB { get; init; }

    /// <summary>Gets the left part of the screen or window.</summary>
    public SceneColorCapturePart LeftCapturePart { get; init; } = new();

    /// <summary>Gets the middle part.</summary>
    public SceneColorCapturePart MiddleCapturePart { get; init; } = new();

    /// <summary>Gets the right part.</summary>
    public SceneColorCapturePart RightCapturePart { get; init; } = new();
}
