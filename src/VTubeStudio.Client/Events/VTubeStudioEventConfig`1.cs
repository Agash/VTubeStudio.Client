using System.Text.Json;

namespace VTubeStudio.Client.Events;

/// <summary>Configures an event.</summary>
/// <typeparam name="TEvent">The event.</typeparam>
public abstract record VTubeStudioEventConfig<TEvent>
    where TEvent : IVTubeStudioEvent<TEvent>
{
    private protected VTubeStudioEventConfig() { }

    internal abstract void Write(Utf8JsonWriter writer);
}
