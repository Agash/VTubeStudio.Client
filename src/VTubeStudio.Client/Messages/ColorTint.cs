using System.Drawing;

namespace VTubeStudio.Client.Messages;

/// <summary>A tint. It only makes darker; white is no tint.</summary>
public sealed record ColorTint
{
    /// <summary>Gets no tint: white, with the scene lighting as the user has it.</summary>
    public static ColorTint None { get; } =
        From(Color.White) with
        {
            MixWithSceneLightingColor = 0,
        };

    /// <summary>Gets the red, 0 to 255.</summary>
    public int ColorR { get; init; }

    /// <summary>Gets the green, 0 to 255.</summary>
    public int ColorG { get; init; }

    /// <summary>Gets the blue, 0 to 255.</summary>
    public int ColorB { get; init; }

    /// <summary>Gets the opacity, 0 to 255.</summary>
    public int ColorA { get; init; } = 255;

    /// <summary>Gets how much of the tint replaces the colour of the scene lighting, 0 to 1.</summary>
    public double MixWithSceneLightingColor { get; init; } = 1;

    /// <summary>Makes a tint of a colour.</summary>
    /// <param name="color">The colour.</param>
    /// <returns>The tint.</returns>
    public static ColorTint From(Color color) =>
        new()
        {
            ColorR = color.R,
            ColorG = color.G,
            ColorB = color.B,
            ColorA = color.A,
        };
}
