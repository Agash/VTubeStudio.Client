using System.Text.Json.Serialization;

namespace VTubeStudio.Client.Messages;

/// <summary>A setting of a visual effect.</summary>
public sealed record PostProcessingSetting
{
    /// <summary>Gets the id preset files use.</summary>
    [JsonPropertyName("internalID")]
    public string InternalId { get; init; } = string.Empty;

    /// <summary>Gets the id to set it with.</summary>
    [JsonPropertyName("enumID")]
    public string Id { get; init; } = string.Empty;

    /// <summary>Gets VTube Studio's description of it.</summary>
    public string Explanation { get; init; } = string.Empty;

    /// <summary>Gets its type. Only the properties of that type have values.</summary>
    public PostProcessingSettingType Type { get; init; }

    /// <summary>Gets a value indicating whether a value above 0 turns the effect on.</summary>
    public bool ActivationConfig { get; init; }

    /// <summary>Gets the number.</summary>
    public double FloatValue { get; init; }

    /// <summary>Gets the lowest number.</summary>
    public double FloatMin { get; init; }

    /// <summary>Gets the highest number.</summary>
    public double FloatMax { get; init; }

    /// <summary>Gets the default number.</summary>
    public double FloatDefault { get; init; }

    /// <summary>Gets the whole number.</summary>
    public int IntValue { get; init; }

    /// <summary>Gets the lowest whole number.</summary>
    public int IntMin { get; init; }

    /// <summary>Gets the highest whole number.</summary>
    public int IntMax { get; init; }

    /// <summary>Gets the default whole number.</summary>
    public int IntDefault { get; init; }

    /// <summary>Gets the colour as RRGGBBAA in hexadecimal digits.</summary>
    public string ColorValue { get; init; } = string.Empty;

    /// <summary>Gets the default colour.</summary>
    public string ColorDefault { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the opacity of the colour counts.</summary>
    public bool ColorHasAlpha { get; init; }

    /// <summary>Gets a value indicating whether it is on.</summary>
    public bool BoolValue { get; init; }

    /// <summary>Gets a value indicating whether it is on by default.</summary>
    public bool BoolDefault { get; init; }

    /// <summary>Gets the text.</summary>
    public string StringValue { get; init; } = string.Empty;

    /// <summary>Gets the default text.</summary>
    public string StringDefault { get; init; } = string.Empty;

    /// <summary>Gets the item's file name.</summary>
    public string SceneItemValue { get; init; } = string.Empty;

    /// <summary>Gets the default item's file name.</summary>
    public string SceneItemDefault { get; init; } = string.Empty;
}
