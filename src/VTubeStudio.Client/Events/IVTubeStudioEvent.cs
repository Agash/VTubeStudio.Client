using System.Text.Json.Serialization.Metadata;

namespace VTubeStudio.Client.Events;

/// <summary>
/// An event of VTube Studio. Implement it for an event this library does not have, such as one of a newer VTube Studio.
/// </summary>
/// <typeparam name="TSelf">The event itself. Its public properties are the fields VTube Studio sends.</typeparam>
public interface IVTubeStudioEvent<TSelf>
    where TSelf : IVTubeStudioEvent<TSelf>
{
    /// <summary>Gets the name VTube Studio knows the event by, such as <c>ModelLoadedEvent</c>.</summary>
    static abstract string EventName { get; }

    /// <summary>Gets how to read the event, from a source-generated JSON context.</summary>
    static abstract JsonTypeInfo<TSelf> JsonTypeInfo { get; }
}
