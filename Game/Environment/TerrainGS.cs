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

    public void Configure()
    {
        // Create definitions
        var deepWater = _t.AddDefinition("DeepWater", new TileDefinition("DeepWater", "Terrain/Water/tile_092"));
        var water = _t.AddDefinition("Water", new TileDefinition("Water", "Terrain/Water/tile_104"));
        var shore = _t.AddDefinition("Shore", new TileDefinition("Shore", "Terrain/isometric_assets/dirt1"));
        var grass = _t.AddDefinition("Grass", new TileDefinition("Grass", "Terrain/isometric_assets/grass1"));
        var stone = _t.AddDefinition("Stone", new TileDefinition("Stone", "Terrain/isometric_assets/stone1"));

        // Add variations
        shore.AddVariation("Dirt2", "Terrain/isometric_assets/dirt2");
        shore.AddVariation("Dirt3", "Terrain/isometric_assets/dirt3");
        shore.AddVariation("Dirt4", "Terrain/isometric_assets/dirt4");

        grass.AddVariation("Grass2", "Terrain/isometric_assets/grass2");
        grass.AddVariation("Grass3", "Terrain/isometric_assets/grass3");

        stone.AddVariation("Stone2", "Terrain/isometric_assets/stone2");
        stone.AddVariation("Stone3", "Terrain/isometric_assets/stone3");
        stone.AddVariation("Stone4", "Terrain/isometric_assets/stone4");

        // Add rules
        deepWater.AddRule(0, 34);
        water.AddRule(34, 40);
        shore.AddRule(40, 43);
        grass.AddRule(43, 100);
    }
}