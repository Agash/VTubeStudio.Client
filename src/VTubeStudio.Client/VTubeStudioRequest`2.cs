using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace VTubeStudio.Client;

/// <summary>
/// The base of every request. Derive from it for a request this library does not have, such as one of a newer VTube
/// Studio.
/// </summary>
/// <typeparam name="TSelf">The request itself. Its public properties are the fields VTube Studio reads.</typeparam>
/// <typeparam name="TResponse">The type of the answer.</typeparam>
public abstract record VTubeStudioRequest<TSelf, TResponse> : VTubeStudioRequest<TResponse>
    where TSelf : VTubeStudioRequest<TSelf, TResponse>
{
    private readonly JsonTypeInfo<TSelf> _requestType;

    /// <summary>Initializes a new instance of the <see cref="VTubeStudioRequest{TSelf, TResponse}"/> class.</summary>
    /// <param name="messageType">The name VTube Studio knows the request by, such as <c>StatisticsRequest</c>.</param>
    /// <param name="requestType">How to write the request, from a source-generated JSON context.</param>
    /// <param name="responseType">How to read the answer, from a source-generated JSON context.</param>
    protected VTubeStudioRequest(
        string messageType,
        JsonTypeInfo<TSelf> requestType,
        JsonTypeInfo<TResponse> responseType
    )
        : base(messageType, responseType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(messageType);
        ArgumentNullException.ThrowIfNull(requestType);
        ArgumentNullException.ThrowIfNull(responseType);
        _requestType = requestType;
    }

    internal sealed override void Write(Utf8JsonWriter writer) =>
        JsonSerializer.Serialize(writer, (TSelf)this, _requestType);
}
