
namespace MiniEngine.Environment;

public sealed class TerrainGenerator
{
    private readonly Perlin _perlin;
    private readonly Perlin _mountainRegions = new(246800);
    private readonly Perlin _mountainNoise = new(678900);

    private readonly Terrain _terrain;

    public TerrainGenerator(int seed, Terrain terrain)
    {
        ArgumentNullException.ThrowIfNull(terrain);

        _perlin = new Perlin(seed);
        _terrain = terrain;
    }

    public void Generate(Chunk chunk)
    {
        ArgumentNullException.ThrowIfNull(chunk);

        var definitions = _terrain.GetDefinitions();

        for (int x = 0; x < Chunk.ChunkSize; x++)
        {
            for (int y = 0; y < Chunk.ChunkSize; y++)
            {
                int worldX = chunk.ChunkX * Chunk.ChunkSize + x;
                int worldY = chunk.ChunkY * Chunk.ChunkSize + y;

                float noiseValue = SampleNoise(worldX, worldY);

                chunk.Tiles[x, y] = SelectTile(noiseValue, definitions);
            }
        }
    }

    public float SampleNoise(int worldX, int worldY)
        => _perlin.SampleOctaves(
            worldX * 0.05f,
            worldY * 0.05f,
            4,
            0.5f,
            2f) * 100f;

    private static TileId SelectTile(float value, IReadOnlyList<TerrainDefinition> definitions)
    {
        foreach (var definition in definitions)
        {
            if (!definition.HasRule)
                continue;

            var rule = definition.TerrainRule;

            if (value >= rule.Min && (value < rule.Max || rule.Max == 100))
                return definition.DefaultTileId;
            
        }

        throw new InvalidOperationException(
            $"TerrainGenerator: No terrain definition found for value {value}.");
    }
}
