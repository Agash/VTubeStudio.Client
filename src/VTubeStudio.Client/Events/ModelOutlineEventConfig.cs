using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures the outline.</summary>
public sealed record ModelOutlineEventConfig()
    : VTubeStudioEventConfig<ModelOutlineEventConfig, ModelOutlineEvent>(
        VTubeStudioJsonContext.Default.ModelOutlineEventConfig
    )
{
    /// <summary>Gets a value indicating whether VTube Studio draws it, to try things out.</summary>
    public bool Draw { get; init; }
}
