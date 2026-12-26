using System.Runtime.InteropServices;

namespace VTubeStudio.Client.Messages;

/// <summary>A place in VTube Studio's window. The middle is 0, 0.</summary>
/// <param name="X">The horizontal position; -1 and 1 are the edges of the window.</param>
/// <param name="Y">The vertical position; -1 is the bottom and 1 the top of the window.</param>
[StructLayout(LayoutKind.Auto)]
public readonly record struct ScenePoint(double X, double Y);
