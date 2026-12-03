namespace MiniEngine.Environment;

public readonly record struct TileDefinition
{
    public string Name { get; init; } 
    public string Texture { get; init; }

    public TileDefinition(string key, string texture)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        ArgumentException.ThrowIfNullOrEmpty(texture);

        Name = key;
        Texture = texture;
    }
}