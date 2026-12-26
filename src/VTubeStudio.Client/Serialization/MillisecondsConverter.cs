using System.Text.Json;
using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Serialization;

internal sealed class MillisecondsConverter : JsonConverter<TimeSpan>
{
    public override TimeSpan Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    ) => TimeSpan.FromMilliseconds(reader.GetDouble());

    public override void Write(
        Utf8JsonWriter writer,
        TimeSpan value,
        JsonSerializerOptions options
    ) => writer.WriteNumberValue(value.TotalMilliseconds);
}
