namespace VTubeStudio.Client.Messages;

/// <summary>Where a model is, how it is turned and how large it is.</summary>
public sealed record ModelPosition
{
    /// <summary>Gets the horizontal position; -1 and 1 are the edges of the window.</summary>
    public double PositionX { get; init; }

    /// <summary>Gets the vertical position; -1 is the bottom and 1 the top of the window.</summary>
    public double PositionY { get; init; }

    /// <summary>Gets the rotation in degrees, clockwise from 0 to 360.</summary>
    public double Rotation { get; init; }

    /// <summary>Gets the size, from -100 to 100.</summary>
    public double Size { get; init; }
}
