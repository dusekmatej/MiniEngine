using MiniEngine.Environment.Configurations;
namespace MiniEngine.Environment;

public class Terrain
{
    public TerrainGenerationConfig GenerationConfig { get; } = new();

    private readonly TileRegistry _registry = new();
    private readonly Dictionary<string, TerrainDefinition> _definitions = new();

    public IReadOnlyCollection<TerrainDefinition> Definitions => _definitions.Values;

    private readonly List<TerrainDefinition> _definitionsList = [];
    private readonly IReadOnlyList<TerrainDefinition> _definitionsReadOnly;

    public IReadOnlyList<TerrainDefinition> GetDefinitions()
        => _definitions.Values.ToList().AsReadOnly();
    
    public TileRegistry TileRegistry => _registry;

    public Terrain()
    {
        _definitionsReadOnly = _definitionsList.AsReadOnly();
    }

    public TerrainDefinition AddDefinition(string terrainKey, TileDefinition defaultTile)
    {
        ArgumentException.ThrowIfNullOrEmpty(terrainKey);

        if (_definitions.ContainsKey(terrainKey))
            throw new InvalidOperationException($"Terrain definition '{terrainKey}' already exists.");

        var defaultTileId = _registry.Register(defaultTile);
        var definition = new TerrainDefinition(terrainKey, defaultTileId, _registry);

        _definitions.Add(terrainKey, definition);
        _definitionsList.Add(definition);

        return definition;
    }

    public void Validate()
    {
        var count = 0;
        var min = new int[Definitions.Count];
        var max = new int[Definitions.Count];

        
        // Split the terrain definitions into two lists
        foreach (var def in Definitions)
        {
            if (!def.HasRule)
                continue;

            min[count] = (int)def.TerrainRule.Min;
            max[count] = (int)def.TerrainRule.Max;
            count++;
        }

        // Sort the terrain definitions by min value (both lists by min) with Insertion Sort
        for (int i = 1; i < count; i++)
        {
            int keyMin = min[i];
            int keyMax = max[i];
            int j = i - 1;

            while (j >= 0 && min[j] > keyMin)
            {
                min[j + 1] = min[j];
                max[j + 1] = max[j];
                j--;
            }

            min[j + 1] = keyMin;
            max[j + 1] = keyMax;
        }
        
        // Check for overlaps in the sorted lists

        if (min[0] != 0)
            throw new InvalidOperationException($"Terrain definitions do not cover the full range of values. - Missing 0");
        
        for (int i = 1; i < count; i++)
        {
            if (min[i] > max[i - 1])
                throw new InvalidOperationException(
                    $"Terrain definitions have a gap between {max[i - 1]} and {min[i]}.");

            if (min[i] < max[i - 1])
                throw new InvalidOperationException(
                    $"Terrain rules overlap: range [{min[i]}, {max[i]}] overlaps with [{min[i - 1]}, {max[i - 1]}].");
        }

        if (max[count - 1] != 100)
            throw new InvalidOperationException($"Terrain definitions do not cover the full range of values. - Missing 100");
    }
}