using System.Buffers;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace VTubeStudio.Client.Internal;

/// <summary>What stands around every message: its type, the id of its request, and where its data is.</summary>
/// <param name="MessageType">The type.</param>
/// <param name="RequestId">The id of the request it answers.</param>
/// <param name="Data">The data, still as JSON.</param>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct Envelope(
    string MessageType,
    string RequestId,
    ReadOnlyMemory<byte> Data
)
{
    /// <summary>Reads a message without reading its data.</summary>
    /// <param name="message">The message.</param>
    /// <returns>The envelope. Its data is a part of the message.</returns>
    public static Envelope Read(ReadOnlyMemory<byte> message)
    {
        Utf8JsonReader reader = new(message.Span);
        string? type = null;
        string? id = null;
        ReadOnlyMemory<byte>? data = null;
        if (!reader.Read() || reader.TokenType is not JsonTokenType.StartObject)
        {
            throw new JsonException("The message is not an object.");
        }

        while (reader.Read() && reader.TokenType is JsonTokenType.PropertyName)
        {
            if (reader.ValueTextEquals("messageType"u8))
            {
                type = type is null ? Text(ref reader) : throw Twice();
            }
            else if (reader.ValueTextEquals("requestID"u8))
            {
                id = id is null ? Text(ref reader) : throw Twice();
            }
            else if (reader.ValueTextEquals("data"u8))
            {
                if (data is not null)
                {
                    throw Twice();
                }

                _ = reader.Read();
                int start = (int)reader.TokenStartIndex;
                reader.Skip();
                data = message[start..(int)reader.BytesConsumed];
            }
            else
            {
                reader.Skip();
            }
        }

        return new(type ?? string.Empty, id ?? string.Empty, data ?? "{}"u8.ToArray());
    }

    /// <summary>Writes a request.</summary>
    /// <typeparam name="TResponse">The type of its answer.</typeparam>
    /// <param name="id">The id its answer comes with.</param>
    /// <param name="request">The request.</param>
    /// <returns>The message.</returns>
    public static ReadOnlyMemory<byte> Write<TResponse>(
        string id,
        VTubeStudioRequest<TResponse> request
    )
    {
        ArrayBufferWriter<byte> message = new();
        using (Utf8JsonWriter writer = new(message))
        {
            writer.WriteStartObject();
            writer.WriteString("apiName"u8, "VTubeStudioPublicAPI"u8);
            writer.WriteString("apiVersion"u8, "1.0"u8);
            writer.WriteString("requestID"u8, id);
            writer.WriteString("messageType"u8, request.MessageType);
            writer.WritePropertyName("data"u8);
            request.Write(writer);
            writer.WriteEndObject();
        }

        return message.WrittenMemory;
    }

    private static JsonException Twice() => new("A key is in the message twice.");

    private static string Text(ref Utf8JsonReader reader) =>
        reader.Read() && reader.TokenType is JsonTokenType.String
            ? reader.GetString() ?? string.Empty
            : throw new JsonException("The type or the id of the message is not a text.");
}
