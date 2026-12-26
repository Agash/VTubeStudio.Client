using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>Asks which ArtMeshes of the model are at a position.</summary>
/// <remarks>VTube Studio 1.35.10 does not know it yet; it is in the documentation.</remarks>
public sealed record ArtMeshAtPositionRequest()
    : VTubeStudioRequest<ArtMeshAtPositionRequest, ArtMeshAtPositionResponse>(
        "ArtMeshAtPositionRequest",
        VTubeStudioJsonContext.Default.ArtMeshAtPositionRequest,
        VTubeStudioJsonContext.Default.ArtMeshAtPositionResponse
    )
{
    /// <summary>Gets the horizontal position; -1 and 1 are the edges of the window.</summary>
    public double X { get; init; }

    /// <summary>Gets the vertical position; -1 is the bottom and 1 the top of the window.</summary>
    public double Y { get; init; }

    /// <summary>Gets how long a dot shows the position, up to 5 seconds. Zero, the default, shows none.</summary>
    [JsonConverter(typeof(SecondsConverter))]
    public TimeSpan Visualize { get; init; }
}
