using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace VTubeStudio.Client;

/// <summary>A request to VTube Studio, with the type of its answer.</summary>
/// <typeparam name="TResponse">The type of the answer.</typeparam>
public abstract record VTubeStudioRequest<TResponse>
{
    private protected VTubeStudioRequest(string messageType, JsonTypeInfo<TResponse> responseType)
    {
        MessageType = messageType;
        ResponseType = responseType;
    }

    /// <summary>Gets the name VTube Studio knows the request by.</summary>
    [JsonIgnore]
    public string MessageType { get; }

    internal JsonTypeInfo<TResponse> ResponseType { get; }

    /// <summary>
    /// Gets a value indicating whether VTube Studio asks the user before it answers. Such a request waits as long as the
    /// user takes, whatever <see cref="VTubeStudioClientOptions.RequestTimeout"/> says.
    /// </summary>
    protected internal virtual bool WaitsForUser => false;

    internal abstract void Write(Utf8JsonWriter writer);
}
