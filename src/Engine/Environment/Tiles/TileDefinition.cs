namespace MiniEngine.Environment;

public readonly record struct TileDefinition
{
    public string Key { get; init; } 
    public string Texture { get; init; }

    public TileDefinition(string key, string texture)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        ArgumentException.ThrowIfNullOrEmpty(texture);

        Key = key;
        Texture = texture;
    }
}