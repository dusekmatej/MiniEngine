namespace MiniEngine.Environment;

/// <summary>
///  The point of this class was in the beginning very simple, but now I have turned it into the core of our whole terrain system,
/// because it makes the most sense to have a complete definition of terrain type in one place. 
/// I CAN NOT FORGET to check every time whether this class has some **TerrainRule**, otherwise it would break the whole generation. (When making generation)
/// </summary>

public sealed class TerrainDefinition
{
    private readonly TileRegistry _registry;
    private readonly List<TileId> _tileIds = [];
    private readonly IReadOnlyList<TileId> _tileIdsView;
    private bool _hasRule = false;

    public TerrainType Type { get; }
    public string Name { get; }
    
    public TerrainRule TerrainRule { get; private set; }
    public bool HasRule => _hasRule;


    public IReadOnlyList<TileId> TileIds => _tileIdsView;

    public TileId DefaultTileId { get; }

    public TerrainDefinition(TerrainType type, string name, TileId defaultTileId, TileRegistry registry)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        Type = type;
        this.Name = name;
        _registry = registry;
        DefaultTileId = defaultTileId;
        
        _tileIds.Add(defaultTileId);
        _tileIdsView = _tileIds.AsReadOnly();
    }

    public TileId AddTile(string name, string texture)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(texture);

        var tileDefinition = new TileDefinition(name, texture);
        var tileId = _registry.Register(tileDefinition);

        _tileIds.Add(tileId);
        return tileId;
    }

    public TileDefinition GetTileDefinition(int index)
        => _registry.Get(_tileIds[index]);

    public void AddRule(int min, int max)
    {
        if (_hasRule)
            throw new InvalidOperationException($"Terrain definition '{Name}' already has a rule defined.");

        TerrainRule = new TerrainRule(min, max);
        _hasRule = true;
    }
}
