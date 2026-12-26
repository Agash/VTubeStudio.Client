using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>A hotkey.</summary>
public sealed record Hotkey
{
    /// <summary>Gets its name, which can be empty.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets what it does.</summary>
    public HotkeyAction Type { get; init; }

    /// <summary>
    /// Gets VTube Studio's description of what it does, also of an action this library does not know.
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the file it uses: an expression, animation or model, or the name of a background.</summary>
    public string File { get; init; } = string.Empty;

    /// <summary>Gets its id.</summary>
    [JsonPropertyName("hotkeyID")]
    public string HotkeyId { get; init; } = string.Empty;

    /// <summary>Gets the keys that trigger it. VTube Studio always leaves this empty, for security.</summary>
    public IReadOnlyList<string> KeyCombination { get; init; } = [];

    /// <summary>Gets the button on the screen that triggers it, 1 (top) to 8 (bottom), or -1.</summary>
    [JsonPropertyName("onScreenButtonID")]
    public int OnScreenButtonId { get; init; }
}
