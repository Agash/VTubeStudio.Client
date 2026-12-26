using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>A point on an ArtMesh: the triangle it is in, and how near it is to each corner.</summary>
public sealed record ArtMeshPoint
{
    /// <summary>Gets the id of the model. Empty is the loaded one.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the id of the ArtMesh. Empty is a random one, when pinning.</summary>
    [JsonPropertyName("artMeshID")]
    public string ArtMeshId { get; init; } = string.Empty;

    /// <summary>Gets the angle in degrees.</summary>
    public double Angle { get; init; }

    /// <summary>Gets the size.</summary>
    public double Size { get; init; }

    /// <summary>Gets the id of the first corner.</summary>
    [JsonPropertyName("vertexID1")]
    public int VertexId1 { get; init; }

    /// <summary>Gets the id of the second corner.</summary>
    [JsonPropertyName("vertexID2")]
    public int VertexId2 { get; init; }

    /// <summary>Gets the id of the third corner.</summary>
    [JsonPropertyName("vertexID3")]
    public int VertexId3 { get; init; }

    /// <summary>Gets the weight of the first corner. The three weights add up to 1.</summary>
    public double VertexWeight1 { get; init; }

    /// <summary>Gets the weight of the second corner.</summary>
    public double VertexWeight2 { get; init; }

    /// <summary>Gets the weight of the third corner.</summary>
    public double VertexWeight3 { get; init; }
}
