using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>How VTube Studio runs.</summary>
public sealed record StatisticsResponse
{
    /// <summary>Gets how long VTube Studio has been running.</summary>
    [JsonConverter(typeof(MillisecondsConverter))]
    public TimeSpan Uptime { get; init; }

    /// <summary>Gets the frames per second.</summary>
    public int Framerate { get; init; }

    /// <summary>Gets the version of VTube Studio.</summary>
    public string VTubeStudioVersion { get; init; } = string.Empty;

    /// <summary>Gets how many plugins the user has allowed.</summary>
    public int AllowedPlugins { get; init; }

    /// <summary>Gets how many plugins are connected.</summary>
    public int ConnectedPlugins { get; init; }

    /// <summary>Gets a value indicating whether Steam started it.</summary>
    public bool StartedWithSteam { get; init; }

    /// <summary>Gets the width of the window in pixels.</summary>
    public int WindowWidth { get; init; }

    /// <summary>Gets the height of the window in pixels.</summary>
    public int WindowHeight { get; init; }

    /// <summary>Gets a value indicating whether the window is full screen.</summary>
    public bool WindowIsFullscreen { get; init; }
}
