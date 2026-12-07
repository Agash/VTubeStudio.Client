using System.Text.Json;
using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Serialization;

/// <summary>
/// Reads an enum VTube Studio sends by member name (it writes <c>Enum.ToString()</c>), mapping a name this version of
/// the library does not know to the enum's default member, so a newer VTube Studio never breaks event delivery.
/// </summary>
/// <typeparam name="TEnum">The enum; its default member must mean "unknown".</typeparam>
public sealed class TolerantEnumConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    /// <inheritdoc/>
    public override TEnum Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    ) =>
        reader.TokenType == JsonTokenType.String
        && Enum.TryParse(reader.GetString(), ignoreCase: false, out TEnum value)
        && Enum.IsDefined(value)
            ? value
            : default;

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteStringValue(value.ToString());
    }
}
