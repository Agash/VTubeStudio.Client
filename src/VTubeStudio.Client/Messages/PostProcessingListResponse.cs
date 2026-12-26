namespace VTubeStudio.Client.Messages;

/// <summary>The visual effects, their settings and the presets, as far as they were asked for.</summary>
public sealed record PostProcessingListResponse
{
    /// <summary>Gets a value indicating whether this computer can show visual effects.</summary>
    public bool PostProcessingSupported { get; init; }

    /// <summary>Gets a value indicating whether the user has them on.</summary>
    public bool PostProcessingActive { get; init; }

    /// <summary>
    /// Gets a value indicating whether they can be changed. The user may have a window open that prevents it.
    /// </summary>
    public bool CanSendPostProcessingUpdateRequestRightNow { get; init; }

    /// <summary>Gets a value indicating whether the user allows the experimental effects.</summary>
    public bool RestrictedEffectsAllowed { get; init; }

    /// <summary>Gets a value indicating whether a preset is on.</summary>
    public bool PresetIsActive { get; init; }

    /// <summary>Gets its name.</summary>
    public string ActivePreset { get; init; } = string.Empty;

    /// <summary>Gets how many presets there are, or 0 when they were not asked for.</summary>
    public int PresetCount { get; init; }

    /// <summary>Gets how many effects are on.</summary>
    public int ActiveEffectCount { get; init; }

    /// <summary>Gets how many effects there are.</summary>
    public int EffectCountBeforeFilter { get; init; }

    /// <summary>Gets how many settings they have.</summary>
    public int ConfigCountBeforeFilter { get; init; }

    /// <summary>Gets how many effects match the filter.</summary>
    public int EffectCountAfterFilter { get; init; }

    /// <summary>Gets how many settings those have.</summary>
    public int ConfigCountAfterFilter { get; init; }

    /// <summary>Gets the effects.</summary>
    public IReadOnlyList<PostProcessingEffect> PostProcessingEffects { get; init; } = [];

    /// <summary>Gets the names of the presets.</summary>
    public IReadOnlyList<string> PostProcessingPresets { get; init; } = [];
}
