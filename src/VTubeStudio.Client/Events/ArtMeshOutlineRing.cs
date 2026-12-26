using System.Text.Json.Serialization;
using VTubeStudio.Client.Messages;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>A ring around a part of an ArtMesh.</summary>
public sealed record ArtMeshOutlineRing
{
    /// <summary>Gets its 20 points, evenly spaced.</summary>
    [JsonConverter(typeof(PointPairsConverter))]
    public IReadOnlyList<ScenePoint> Points { get; init; } = [];
}
