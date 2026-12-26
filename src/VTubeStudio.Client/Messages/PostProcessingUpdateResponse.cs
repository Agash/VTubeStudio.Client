namespace VTubeStudio.Client.Messages;

/// <summary>The visual effects were changed.</summary>
public sealed record PostProcessingUpdateResponse
{
    /// <summary>Gets a value indicating whether they are on.</summary>
    public bool PostProcessingActive { get; init; }

    /// <summary>Gets a value indicating whether a preset is on.</summary>
    public bool PresetIsActive { get; init; }

    /// <summary>Gets its name.</summary>
    public string ActivePreset { get; init; } = string.Empty;

    /// <summary>Gets how many effects are on.</summary>
    public int ActiveEffectCount { get; init; }
}
