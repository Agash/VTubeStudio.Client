using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>An expression.</summary>
public sealed record ExpressionInfo
{
    /// <summary>Gets its name, the file without <c>.exp3.json</c>.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets its file.</summary>
    public string File { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is on.</summary>
    public bool Active { get; init; }

    /// <summary>Gets a value indicating whether it goes off when its hotkey is let go.</summary>
    public bool DeactivateWhenKeyIsLetGo { get; init; }

    /// <summary>Gets a value indicating whether it goes off by itself after a while.</summary>
    [JsonPropertyName("autoDeactivateAfterSeconds")]
    public bool AutoDeactivates { get; init; }

    /// <summary>Gets how long it stays on when it goes off by itself.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    [JsonPropertyName("secondsRemaining")]
    public TimeSpan TimeRemaining { get; init; }

    /// <summary>Gets how long ago it was last on.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    [JsonPropertyName("secondsSinceLastActive")]
    public TimeSpan TimeSinceLastActive { get; init; }

    /// <summary>Gets the hotkeys that use it. Empty unless asked for with the details.</summary>
    public IReadOnlyList<ExpressionHotkey> UsedInHotkeys { get; init; } = [];

    /// <summary>Gets the Live2D parameters it changes. Empty unless asked for with the details.</summary>
    public IReadOnlyList<ExpressionParameter> Parameters { get; init; } = [];
}
