using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Configures the test event.</summary>
public sealed record TestEventConfig()
    : VTubeStudioEventConfig<TestEventConfig, TestEvent>(
        VTubeStudioJsonContext.Default.TestEventConfig
    )
{
    /// <summary>Gets the text that comes back with every event, up to 32 characters.</summary>
    public string? TestMessageForEvent { get; init; }
}
