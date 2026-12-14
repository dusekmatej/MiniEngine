
using MiniEngine.Environment;

namespace MiniEngine.Game.Environment;

public sealed class TerrainGeneration
{
    public const int MaximumHeight = 18;
    public const int PlainsHeight = 1;
    public const float MountainThreshold = 0.60f;

    private readonly Terrain _terrain = new();
    private readonly TerrainGenerator _generator;

    private readonly Perlin _grassCoverage = new(91234);
    private readonly Perlin _mountainRegions = new(24680);
    private readonly Perlin _mountainDetail = new(67890);

    private readonly TerrainDefinition _deepWater;
    private readonly TerrainDefinition _water;
    private readonly TerrainDefinition _shore;
    private readonly TerrainDefinition _grass;
    private readonly TerrainDefinition _stone;

    public TileRegistry TileDefinitions => _terrain.TileRegistry;

    public TerrainGeneration()
    {
        // Define terrain types & their variations.
        _deepWater = _terrain.AddDefinition("DeepWater", new TileDefinition("deep-water", "Terrain/Water/tile_092"));
        
        _water = _terrain.AddDefinition("Water", new TileDefinition("water", "Terrain/Water/tile_104"));
        
        _shore = _terrain.AddDefinition("Shore", new TileDefinition("shore", "Terrain/isometric_assets/dirt1"));
        _shore.AddVariation("shore-dirt-2", "Terrain/isometric_assets/dirt2");
        _shore.AddVariation("shore-dirt-3", "Terrain/isometric_assets/dirt3");
        _shore.AddVariation("shore-dirt-4", "Terrain/isometric_assets/dirt4");

        _grass = _terrain.AddDefinition("Grass", new TileDefinition("grass", "Terrain/isometric_assets/grass1"));
        _grass.AddVariation("grass-2", "Terrain/isometric_assets/grass2");
        _grass.AddVariation("grass-3", "Terrain/isometric_assets/grass3");

        // Stone is used by height generation, not noise rules.
        _stone = _terrain.AddDefinition("Stone", new TileDefinition("stone", "Terrain/isometric_assets/stone1"));
        _stone.AddVariation("stone-2", "Terrain/isometric_assets/stone2");
        _stone.AddVariation("stone-3", "Terrain/isometric_assets/stone3");
        _stone.AddVariation("stone-4", "Terrain/isometric_assets/stone4");

        // Add rules 

        _deepWater.AddRule(0, 35);
        _water.AddRule(35, 41);
        _shore.AddRule(41, 43);
        _grass.AddRule(43, 100);

        // Validate configuration before generating anything.
        _terrain.Validate();

        _generator = new TerrainGenerator(12345, _terrain);
    }

    public Chunk Generate(int chunkX, int chunkY)
    {
        var chunk = new Chunk(chunkX, chunkY);
        _generator.Generate(chunk);

        for (int x = 0; x < Chunk.ChunkSize; x++)
        {
            for (int y = 0; y < Chunk.ChunkSize; y++)
            {
                int worldX = chunkX * Chunk.ChunkSize + x;
                int worldY = chunkY * Chunk.ChunkSize + y;

                uint variation = CoordinateHash(worldX, worldY);
                int height = GetHeight(worldX, worldY);

                TileId ground = chunk.Tiles[x, y];

                // Select terrain based on height.
                TerrainDefinition selectedTerrain;

                if (height >= 9)
                    selectedTerrain = _stone;
                else if (height >= 6)
                    selectedTerrain = _shore;
                else if (height > 0)
                    selectedTerrain = _grass;
                else if (ground == _deepWater.DefaultTileId)
                    selectedTerrain = _deepWater;
                else if (ground == _water.DefaultTileId)
                    selectedTerrain = _water;
                else
                    selectedTerrain = _shore;

                // Variations are owned by TerrainDefinition.
                var variants = selectedTerrain.TileIds;
                int variantIndex = (int)(variation % (uint)variants.Count);

                if (selectedTerrain == _grass)
                {
                    float coverage = _grassCoverage.Sample(
                        worldX * 0.08f,
                        worldY * 0.08f);

                    variantIndex = 0;

                    if (coverage < 0.43f)
                        variantIndex = 1;
                    else if (coverage > 0.57f)
                        variantIndex = 2;
                }

                chunk.Tiles[x, y] = variants[variantIndex];
                chunk.Heights[x, y] = height;
            }
        }

        return chunk;
    }

    public int GetHeight(int worldX, int worldY)
    {
        int plainsHeight = 0;

        if (_generator.SampleNoise(worldX, worldY) >= 43f)
            plainsHeight = PlainsHeight;

        float region = _mountainRegions.SampleOctaves(
            worldX * 0.008f + 17f,
            worldY * 0.008f - 9f,
            2,
            0.45f,
            2f);

        if (region <= MountainThreshold)
            return plainsHeight;

        float influence = Math.Clamp(
            (region - MountainThreshold) / 0.18f,
            0f,
            1f);

        influence = influence * influence * (3f - 2f * influence);

        float detail = _mountainDetail.SampleOctaves(
            worldX * 0.025f,
            worldY * 0.025f,
            3,
            0.4f,
            2f);

        float ridge = 1f - MathF.Abs(detail * 2f - 1f);

        int mountainHeight = (int)MathF.Round(
            influence * MaximumHeight * (0.6f + ridge * 0.4f));

        return Math.Max(plainsHeight, mountainHeight);
    }

    private static uint CoordinateHash(int x, int y)
    {
        unchecked
        {
            uint hash = (uint)x * 374761393u
                + (uint)y * 668265263u
                + 12345u;

            hash = (hash ^ (hash >> 13)) * 1274126177u;

            return hash ^ (hash >> 16);
        }
    }
}
