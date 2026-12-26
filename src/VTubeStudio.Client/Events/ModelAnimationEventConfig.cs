using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures which animations are told of.</summary>
public sealed record ModelAnimationEventConfig()
    : VTubeStudioEventConfig<ModelAnimationEventConfig, ModelAnimationEvent>(
        VTubeStudioJsonContext.Default.ModelAnimationEventConfig
    )
{
    /// <summary>Gets a value indicating whether Live2D items are left out.</summary>
    public bool IgnoreLive2DItems { get; init; }

    /// <summary>Gets a value indicating whether idle animations are left out.</summary>
    public bool IgnoreIdleAnimations { get; init; }
}
