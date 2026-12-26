using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Changes how an item looks and plays. Not for Live2D items.</summary>
public sealed record ItemAnimationControlRequest()
    : VTubeStudioRequest<ItemAnimationControlRequest, ItemAnimationControlResponse>(
        "ItemAnimationControlRequest",
        VTubeStudioJsonContext.Default.ItemAnimationControlRequest,
        VTubeStudioJsonContext.Default.ItemAnimationControlResponse
    )
{
    /// <summary>Gets the item's id.</summary>
    [JsonPropertyName("itemInstanceID")]
    public required string ItemInstanceId { get; init; }

    /// <summary>Gets the frames per second, 0.1 to 120, or null to keep them.</summary>
    public double? Framerate { get; init; }

    /// <summary>Gets the frame to jump to, or null.</summary>
    public int? Frame { get; init; }

    /// <summary>Gets the brightness, 0 to 1, or null to keep it.</summary>
    public double? Brightness { get; init; }

    /// <summary>Gets the opacity, 0 to 1, or null to keep it.</summary>
    public double? Opacity { get; init; }

    /// <summary>Gets the frames the animation stops at, none to remove them, or null to keep them.</summary>
    public IReadOnlyList<int>? AutoStopFrames { get; init; }

    /// <summary>Gets a value indicating whether the animation plays, or null to keep it as it is.</summary>
    public bool? AnimationPlayState { get; init; }

    [JsonInclude]
    internal bool SetAutoStopFrames => AutoStopFrames is not null;

    [JsonInclude]
    internal bool SetAnimationPlayState => AnimationPlayState is not null;
}
