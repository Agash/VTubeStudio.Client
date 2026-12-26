namespace VTubeStudio.Client.Messages;

/// <summary>An item file.</summary>
public sealed record ItemFile
{
    /// <summary>Gets its name, which no other has. Upper and lower case differ.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets its kind.</summary>
    public ItemType Type { get; init; }

    /// <summary>Gets how many items in the scene are made of it.</summary>
    public int LoadedCount { get; init; }
}
