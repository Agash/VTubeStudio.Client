using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>The physics settings of the loaded model, as the user set them.</summary>
public sealed record ModelPhysicsResponse
{
    /// <summary>Gets a value indicating whether a model is loaded. Everything else is empty without one.</summary>
    public bool ModelLoaded { get; init; }

    /// <summary>Gets the model's name.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets the model's id.</summary>
    [JsonPropertyName("modelID")]
    public string ModelId { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the model has working physics.</summary>
    public bool ModelHasPhysics { get; init; }

    /// <summary>Gets a value indicating whether the user has physics on for it.</summary>
    public bool PhysicsSwitchedOn { get; init; }

    /// <summary>Gets a value indicating whether the user has legacy physics on for it.</summary>
    public bool UsingLegacyPhysics { get; init; }

    /// <summary>Gets the frames per second of the physics: 30, 60, 120, or -1 for those of the app.</summary>
    [JsonPropertyName("physicsFPSSetting")]
    public int PhysicsFpsSetting { get; init; }

    /// <summary>Gets the strength, 0 to 100. 50 is as in the Live2D Cubism Editor.</summary>
    public int BaseStrength { get; init; }

    /// <summary>Gets the wind, 0 to 100.</summary>
    public int BaseWind { get; init; }

    /// <summary>Gets a value indicating whether a plugin overrides the settings at the moment.</summary>
    public bool ApiPhysicsOverrideActive { get; init; }

    /// <summary>Gets the name of that plugin.</summary>
    public string ApiPhysicsOverridePluginName { get; init; } = string.Empty;

    /// <summary>Gets the physics groups of the model.</summary>
    public IReadOnlyList<PhysicsGroup> PhysicsGroups { get; init; } = [];
}
