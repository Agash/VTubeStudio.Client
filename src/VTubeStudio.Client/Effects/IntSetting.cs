using System.Globalization;

namespace VTubeStudio.Client.Effects;

/// <summary>A setting that is a whole number.</summary>
public sealed record IntSetting : EffectSetting
{
    internal IntSetting(VisualEffect effect, string id, int min, int max, int initial)
        : base(effect, id)
    {
        Min = min;
        Max = max;
        Default = initial;
    }

    /// <summary>Gets the lowest value.</summary>
    public int Min { get; }

    /// <summary>Gets the highest value.</summary>
    public int Max { get; }

    /// <summary>Gets the default.</summary>
    public int Default { get; }

    /// <summary>Gives the setting a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>What to send.</returns>
    public EffectValue To(int value) => Value(value.ToString(CultureInfo.InvariantCulture));
}
