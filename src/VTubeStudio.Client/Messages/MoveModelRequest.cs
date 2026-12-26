using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Moves, turns and resizes the loaded model. A new move replaces one that is under way.</summary>
public sealed record MoveModelRequest()
    : VTubeStudioRequest<MoveModelRequest, EmptyResponse>(
        "MoveModelRequest",
        VTubeStudioJsonContext.Default.MoveModelRequest,
        VTubeStudioJsonContext.Default.EmptyResponse
    )
{
    /// <summary>Gets how long the move takes, up to 2 seconds. Zero, the default, moves at once.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    [JsonPropertyName("timeInSeconds")]
    public TimeSpan Duration { get; init; }

    /// <summary>Gets a value indicating whether the values are added to the present ones.</summary>
    public bool ValuesAreRelativeToModel { get; init; }

    /// <summary>Gets the horizontal position, -1000 to 1000, or null to keep it.</summary>
    public double? PositionX { get; init; }

    /// <summary>Gets the vertical position, -1000 to 1000, or null to keep it.</summary>
    public double? PositionY { get; init; }

    /// <summary>Gets the rotation in degrees, -360 to 360, or null to keep it.</summary>
    public double? Rotation { get; init; }

    /// <summary>Gets the size, -100 to 100, or null to keep it.</summary>
    public double? Size { get; init; }
}
