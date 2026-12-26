using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The size of VTube Studio's window.</summary>
/// <param name="Width">The width in pixels.</param>
/// <param name="Height">The height in pixels.</param>
[StructLayout(LayoutKind.Auto)]
public readonly record struct WindowSize(
    [property: JsonPropertyName("x")] int Width,
    [property: JsonPropertyName("y")] int Height
);
