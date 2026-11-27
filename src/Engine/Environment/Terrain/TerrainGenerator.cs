namespace MiniEngine.Environment;

public class TerrainGenerator
{
    private readonly Perlin _perlin;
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

        if (_terrain.Rules.Count == 0)
            throw new InvalidOperationException("TerrainGenerator: No terrain rules defined!");

        for (int x = 0; x < Chunk.ChunkSize; x++)
        {
            for (int y = 0; y < Chunk.ChunkSize; y++)
            {
                var worldX = chunk.ChunkX * Chunk.ChunkSize + x;
                var worldY = chunk.ChunkY * Chunk.ChunkSize + y;

                float noiseValue = SampleNoise(worldX, worldY);
                chunk.Tiles[x, y] = SelectTile(noiseValue);
            }
        }
    }

    public float SampleNoise(int worldX, int worldY)
        => _perlin.SampleOctaves(worldX * 0.05f, worldY * 0.05f, 4, 0.5f, 2f) * 100f;


    private TileId SelectTile(float value)
    {
        foreach (TerrainRule rule in _terrain.Rules)
            if (value >= rule.Min && (value < rule.Max || rule.Max == 100))
                return rule.Tile;

        throw new InvalidOperationException($"TerrainGenerator: No terrain rule found for value {value}.");
    }
}