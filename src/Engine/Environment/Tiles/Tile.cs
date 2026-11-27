namespace MiniEngine.Environment;

public readonly record struct Tile
{
    public TileId DefinitionId { get; }
    public bool IsEmpty => !DefinitionId.IsValid;

    public static Tile Empty => default;

    public Tile(TileId definitionId)
    {
        if (!definitionId.IsValid)
            throw new ArgumentException($"Tile definition id '{definitionId.Value}' is invalid.");

        DefinitionId = definitionId;
    }
}