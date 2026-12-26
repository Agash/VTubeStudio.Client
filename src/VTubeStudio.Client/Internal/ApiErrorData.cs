using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Internal;

internal sealed record ApiErrorData
{
    [JsonPropertyName("errorID")]
    public VTubeStudioErrorId ErrorId { get; init; }

    public string Message { get; init; } = string.Empty;
}
