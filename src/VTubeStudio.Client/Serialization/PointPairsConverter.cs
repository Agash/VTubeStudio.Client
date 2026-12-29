using System.Text.Json;
using System.Text.Json.Serialization;
using VTubeStudio.Client.Messages;

namespace VTubeStudio.Client.Serialization;

/// <summary>Reads and writes points that are sent as one list of numbers: x, y, x, y.</summary>
public sealed class PointPairsConverter : JsonConverter<IReadOnlyList<ScenePoint>>
{
    /// <inheritdoc/>
    public override IReadOnlyList<ScenePoint> Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType is not JsonTokenType.StartArray)
        {
            throw new JsonException("The points are not a list.");
        }

        List<ScenePoint> points = [with(capacity: 20)];
        while (reader.Read() && reader.TokenType is not JsonTokenType.EndArray)
        {
            double x = reader.GetDouble();
            if (!reader.Read() || reader.TokenType is not JsonTokenType.Number)
            {
                throw new JsonException("A point has no vertical position.");
            }

            points.Add(new(x, reader.GetDouble()));
        }

        return points;
    }

    /// <inheritdoc/>
    public override void Write(
        Utf8JsonWriter writer,
        IReadOnlyList<ScenePoint> value,
        JsonSerializerOptions options
    )
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        writer.WriteStartArray();
        foreach (ScenePoint point in value)
        {
            writer.WriteNumberValue(point.X);
            writer.WriteNumberValue(point.Y);
        }

        writer.WriteEndArray();
    }
}
