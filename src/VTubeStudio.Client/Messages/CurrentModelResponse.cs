using System.Text.Json.Serialization;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The loaded model.</summary>
public sealed record CurrentModelResponse
{
    /// <summary>Gets a value indicating whether a model is loaded. Everything else is empty without one.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets the name of the model's <c>.vtube.json</c> file.</summary>
    public string VtsModelName { get; init; } = string.Empty;

    /// <summary>Gets the name of the model's icon file, empty without an icon.</summary>
    public string VtsModelIconName { get; init; } = string.Empty;

    /// <summary>Gets the name of the model's <c>.model3.json</c> file.</summary>
    public string Live2DModelName { get; init; } = string.Empty;

    /// <summary>Gets how long the model took to load.</summary>
    [JsonConverter(typeof(MillisecondsConverter))]
    public TimeSpan ModelLoadTime { get; init; }

    /// <summary>Gets how long ago the model was loaded.</summary>
    [JsonConverter(typeof(MillisecondsConverter))]
    public TimeSpan TimeSinceModelLoaded { get; init; }

    /// <summary>Gets how many Live2D parameters it has.</summary>
    public int NumberOfLive2DParameters { get; init; }

    /// <summary>Gets how many ArtMeshes it has.</summary>
    public int NumberOfLive2DArtmeshes { get; init; }

    /// <summary>Gets a value indicating whether it has a physics file.</summary>
    public bool HasPhysicsFile { get; init; }

    /// <summary>Gets how many textures it has.</summary>
    public int NumberOfTextures { get; init; }

    /// <summary>Gets the size of its textures in pixels.</summary>
    public int TextureResolution { get; init; }

    /// <summary>Gets where it is, how it is turned and how large it is.</summary>
    public ModelPosition ModelPosition { get; init; } = new();
}
