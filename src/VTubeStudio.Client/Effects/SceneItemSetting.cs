namespace VTubeStudio.Client.Effects;

/// <summary>A setting that is an item file, used as a picture.</summary>
public sealed record SceneItemSetting : EffectSetting
{
    internal SceneItemSetting(VisualEffect effect, string id)
        : base(effect, id) { }

    /// <summary>Gives the setting a picture.</summary>
    /// <param name="itemFileName">The name of a PNG or JPG item file.</param>
    /// <returns>What to send.</returns>
    public EffectValue To(string itemFileName)
    {
        ArgumentNullException.ThrowIfNull(itemFileName);
        return Value(itemFileName);
    }
}
