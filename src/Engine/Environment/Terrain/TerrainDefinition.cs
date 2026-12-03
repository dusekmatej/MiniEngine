namespace MiniEngine.Environment;

public sealed class TerrainDefinition
{
    public bool HasRule => _hasRule;
    private bool _hasRule = false;
    public string TerrainKey { get; }
    public TileId DefaultTileId { get; }
    public TerrainRule TerrainRule { get; private set; }
    private readonly List<TileId> _tileIds = [];
    public readonly List<HeightRule> _heightRules = new();
    public IReadOnlyList<HeightRule> HeightRules => _heightRules;
    public IReadOnlyList<TileId> TileIds => _tileIdsView;


    private readonly TileRegistry _registry;
    private readonly IReadOnlyList<TileId> _tileIdsView;

    public TerrainDefinition(string terrainKey, TileId defaultTileId, TileRegistry registry)
    {
        ArgumentException.ThrowIfNullOrEmpty(terrainKey);

        TerrainKey = terrainKey;
        _registry = registry;
        DefaultTileId = defaultTileId;
        
        _tileIds.Add(defaultTileId);
        _tileIdsView = _tileIds.AsReadOnly();
    }

    public TileId AddVariation(string name, string texture)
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

    public void AddRule(float min, float max)
    {
        if (_hasRule)
            throw new InvalidOperationException($"Terrain definition '{TerrainKey}' already has a rule defined.");

        if (!float.IsFinite(min) || !float.IsFinite(max) || min < 0 || max < 0 || min > max)
            throw new ArgumentException($"Invalid min/max values for terrain definition '{TerrainKey}': min={min}, max={max}");

        TerrainRule = new TerrainRule(min, max);
        _hasRule = true;
    }

    public void AddHeightRule(int min, int max)
    {
        if (min >= max)
            throw new ArgumentException("Minimum height must be smaller than than maximum height.");

        _heightRules.Add(new HeightRule(min, max));
    }
}
