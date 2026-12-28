using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace VTubeStudio.Client.Events;

/// <summary>Configures an event.</summary>
/// <typeparam name="TEvent">The event.</typeparam>
public abstract record VTubeStudioEventConfig<TEvent>
    where TEvent : IVTubeStudioEvent<TEvent>
{
    private protected VTubeStudioEventConfig() { }

    internal abstract void Write(Utf8JsonWriter writer);
}

/// <summary>The base of every configuration of an event.</summary>
/// <typeparam name="TSelf">The configuration itself. Its public properties are the fields VTube Studio reads.</typeparam>
/// <typeparam name="TEvent">The event.</typeparam>
public abstract record VTubeStudioEventConfig<TSelf, TEvent> : VTubeStudioEventConfig<TEvent>
    where TSelf : VTubeStudioEventConfig<TSelf, TEvent>
    where TEvent : IVTubeStudioEvent<TEvent>
{
    private readonly JsonTypeInfo<TSelf> _configType;

    /// <summary>Initializes a new instance of the <see cref="VTubeStudioEventConfig{TSelf, TEvent}"/> class.</summary>
    /// <param name="configType">How to write the configuration, from a source-generated JSON context.</param>
    protected VTubeStudioEventConfig(JsonTypeInfo<TSelf> configType)
    {
        ArgumentNullException.ThrowIfNull(configType);
        _configType = configType;
    }

    internal sealed override void Write(Utf8JsonWriter writer) =>
        JsonSerializer.Serialize(writer, (TSelf)this, _configType);
}
