using System.Text.Json;
using System.Text.Json.Serialization;
using VTubeStudio.Client.Events;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Tests;

/// <summary>An app can put the types of the library into a JSON context of its own.</summary>
[TestClass]
public sealed partial class AppJsonTests
{
    [TestMethod]
    public void Messages_InAContextOfTheApp_AreReadAsWritten()
    {
        StatisticsResponse statistics = new() { Uptime = TimeSpan.FromSeconds(1.5) };
        string json = JsonSerializer.Serialize(
            statistics,
            AppJsonContext.Default.StatisticsResponse
        );
        Assert.Contains("\"Uptime\":1500,", json);
        Assert.AreEqual(
            statistics,
            JsonSerializer.Deserialize(json, AppJsonContext.Default.StatisticsResponse)
        );

        json = JsonSerializer.Serialize(
            new ArtMeshOutlineRing { Points = [new(1, 2), new(3, 4)] },
            AppJsonContext.Default.ArtMeshOutlineRing
        );
        Assert.AreEqual("""{"Points":[1,2,3,4]}""", json);
        ArtMeshOutlineRing? ring = JsonSerializer.Deserialize(
            json,
            AppJsonContext.Default.ArtMeshOutlineRing
        );
        Assert.IsNotNull(ring);
        Assert.AreSequenceEqual([new ScenePoint(1, 2), new ScenePoint(3, 4)], ring.Points);
    }

    [JsonSourceGenerationOptions(
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true
    )]
    [JsonSerializable(typeof(ArtMeshOutlineRing))]
    [JsonSerializable(typeof(ExpressionInfo))]
    [JsonSerializable(typeof(StatisticsResponse))]
    private sealed partial class AppJsonContext : JsonSerializerContext;
}
