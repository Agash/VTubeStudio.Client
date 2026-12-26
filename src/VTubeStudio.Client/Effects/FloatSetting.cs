using System.Globalization;

namespace VTubeStudio.Client.Effects;

/// <summary>A setting that is a number.</summary>
public sealed record FloatSetting : EffectSetting
{
    internal FloatSetting(VisualEffect effect, string id, double min, double max, double initial)
        : base(effect, id)
    {
        Min = min;
        Max = max;
        Default = initial;
    }

    /// <summary>Gets the lowest value.</summary>
    public double Min { get; }

    /// <summary>Gets the highest value.</summary>
    public double Max { get; }

    /// <summary>Gets the default.</summary>
    public double Default { get; }

    /// <summary>Gives the setting a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>What to send.</returns>
    public EffectValue To(double value) => Value(value.ToString(CultureInfo.InvariantCulture));
}
