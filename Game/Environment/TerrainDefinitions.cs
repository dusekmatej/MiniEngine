namespace MiniEngine.Environment;

public class TerrainDefinitions
{
    private readonly Dictionary<TileId, TileId[]> _variations = new();

    public TileId _grass { get; }
    public TileId _earth { get; }
    public TileId _stone { get; }

    private Terrain _t;

    public TerrainDefinitions(Terrain t)
    {
        ArgumentNullException.ThrowIfNull(t);
        _t = t;
    }

    public void Define()
    {
        _t.Add(TerrainType.DeepWater,"DeepWater", "Terrain/Water/tile_092", 0, 34);
        _t.Add(TerrainType.Water, "Water", "Terrain/Water/tile_104", 34, 40);
        _t.Add(TerrainType.Shore, "Shore", "Terrain/isometric_assets/dirt1", 40, 43);
        _t.Add(TerrainType.Grass, "Grass", "Terrain/isometric_assets/grass1", 43, 100);
    }
}