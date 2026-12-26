using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures which expressions are told of.</summary>
public sealed record ExpressionToggledEventConfig()
    : VTubeStudioEventConfig<ExpressionToggledEventConfig, ExpressionToggledEvent>(
        VTubeStudioJsonContext.Default.ExpressionToggledEventConfig
    )
{
    /// <summary>Gets a value indicating whether the state of every expression comes after subscribing.</summary>
    public bool SendAllActiveStatesOnSubscription { get; init; }

    /// <summary>Gets a value indicating whether Live2D items are left out.</summary>
    public bool IgnoreLive2DItems { get; init; }
}
