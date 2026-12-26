using System.Text.Json.Serialization.Metadata;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Events;

/// <summary>Comes every second, to try events with.</summary>
public sealed record TestEvent : IVTubeStudioEvent<TestEvent>
{
    /// <inheritdoc/>
    static string IVTubeStudioEvent<TestEvent>.EventName => "TestEvent";

    /// <inheritdoc/>
    static JsonTypeInfo<TestEvent> IVTubeStudioEvent<TestEvent>.JsonTypeInfo =>
        VTubeStudioJsonContext.Default.TestEvent;

    /// <summary>Gets the text of the configuration.</summary>
    public string YourTestMessage { get; init; } = string.Empty;

    /// <summary>Gets how many seconds VTube Studio has been running.</summary>
    public long Counter { get; init; }
}
