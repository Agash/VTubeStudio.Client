using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>
/// Pins an item to the model, or takes it off. Without more than the item it is pinned as it is, at a random place.
/// </summary>
public sealed record ItemPinRequest()
    : VTubeStudioRequest<ItemPinRequest, ItemPinResponse>(
        "ItemPinRequest",
        VTubeStudioJsonContext.Default.ItemPinRequest,
        VTubeStudioJsonContext.Default.ItemPinResponse
    )
{
    /// <summary>Gets the item's id.</summary>
    [JsonPropertyName("itemInstanceID")]
    public required string ItemInstanceId { get; init; }

    /// <summary>Gets a value indicating whether to pin it or to take it off.</summary>
    public bool Pin { get; init; } = true;

    /// <summary>Gets what the angle of <see cref="PinInfo"/> is relative to.</summary>
    public PinAngle AngleRelativeTo { get; init; }

    /// <summary>Gets what the size of <see cref="PinInfo"/> is relative to.</summary>
    public PinSize SizeRelativeTo { get; init; }

    /// <summary>Gets which place of the ArtMesh it is pinned to.</summary>
    public PinPlace VertexPinType { get; init; }

    /// <summary>Gets the ArtMesh, the angle, the size and, for <see cref="PinPlace.Provided"/>, the point.</summary>
    public ArtMeshPoint PinInfo { get; init; } = new();
}
