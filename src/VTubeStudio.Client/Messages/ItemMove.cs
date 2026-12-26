using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Moves, turns and resizes one item.</summary>
public sealed record ItemMove
{
    /// <summary>Gets the item's id.</summary>
    [JsonPropertyName("itemInstanceID")]
    public required string ItemInstanceId { get; init; }

    /// <summary>Gets how long the move takes, up to 30 seconds. Zero, the default, moves at once.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    [JsonPropertyName("timeInSeconds")]
    public TimeSpan Duration { get; init; }

    /// <summary>Gets how the move starts and ends.</summary>
    public ItemFadeMode FadeMode { get; init; }

    /// <summary>Gets the horizontal position, or null to keep it.</summary>
    public double? PositionX { get; init; }

    /// <summary>Gets the vertical position, or null to keep it.</summary>
    public double? PositionY { get; init; }

    /// <summary>Gets the size, 0 to 1, or null to keep it.</summary>
    public double? Size { get; init; }

    /// <summary>Gets the rotation in degrees, or null to keep it.</summary>
    public double? Rotation { get; init; }

    /// <summary>Gets its place in the order, or null to keep it.</summary>
    public int? Order { get; init; }

    /// <summary>Gets a value indicating whether it is mirrored, or null to keep it as it is.</summary>
    public bool? Flip { get; init; }

    /// <summary>Gets a value indicating whether the user can stop the move by dragging the item.</summary>
    public bool UserCanStop { get; init; }

    [JsonInclude]
    internal bool SetFlip => Flip is not null;
}
