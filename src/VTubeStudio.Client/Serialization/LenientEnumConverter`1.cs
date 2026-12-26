using System.Text.Json;
using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Serialization;

/// <summary>
/// Reads and writes the names of an enum. A name it does not have, which a newer VTube Studio can send, becomes
/// <c>Unknown</c> where the enum has that, and otherwise its first value.
/// </summary>
/// <typeparam name="TEnum">The enum.</typeparam>
internal sealed class LenientEnumConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    private static readonly TEnum _unknown = Enum.TryParse("Unknown", out TEnum unknown)
        ? unknown
        : default;

    public override TEnum Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    ) =>
        Enum.TryParse(reader.GetString(), ignoreCase: true, out TEnum value)
        && Enum.IsDefined(value)
            ? value
            : _unknown;

    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}
