using System.Drawing;
using System.Globalization;

namespace VTubeStudio.Client.Effects;

/// <summary>A setting that is a colour.</summary>
public sealed record ColorSetting : EffectSetting
{
    internal ColorSetting(VisualEffect effect, string id, string initial)
        : base(effect, id) =>
        Default = Color.FromArgb(
            int.Parse("FF" + initial, NumberStyles.HexNumber, CultureInfo.InvariantCulture)
        );

    /// <summary>Gets the default.</summary>
    public Color Default { get; }

    /// <summary>Gives the setting a colour.</summary>
    /// <param name="color">The colour. Not every setting uses its opacity.</param>
    /// <returns>What to send.</returns>
    public EffectValue To(Color color) =>
        Value($"{color.R:X2}{color.G:X2}{color.B:X2}{color.A:X2}");
}
