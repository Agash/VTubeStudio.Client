using System.Text.Json;
using VTubeStudio.Client.Serialization;

namespace VTubeStudio.Client.Internal;

/// <summary>Starts or stops an event for the connection.</summary>
/// <param name="EventName">The event.</param>
/// <param name="WriteConfig">Writes its configuration, or null to stop it.</param>
internal sealed record EventSubscriptionRequest(
    string EventName,
    Action<Utf8JsonWriter>? WriteConfig
)
    : VTubeStudioRequest<EventSubscriptionResponse>(
        "EventSubscriptionRequest",
        VTubeStudioJsonContext.Default.EventSubscriptionResponse
    )
{
    internal override void Write(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteString("eventName"u8, EventName);
        writer.WriteBoolean("subscribe"u8, WriteConfig is not null);
        if (WriteConfig is not null)
        {
            writer.WritePropertyName("config"u8);
            WriteConfig(writer);
        }

        writer.WriteEndObject();
    }
}
