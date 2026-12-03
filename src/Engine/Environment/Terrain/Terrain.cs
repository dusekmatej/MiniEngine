namespace MiniEngine.Environment;

public class Terrain
{
    private readonly TileRegistry _registry = new();
    private readonly Dictionary<string, TerrainDefinition> _definitions = new();

    public IReadOnlyCollection<TerrainDefinition> Definitions => _definitions.Values;

    private readonly List<TerrainDefinition> _definitionsList = [];
    private readonly IReadOnlyList<TerrainDefinition> _definitionsReadOnly;

    public IReadOnlyList<TerrainDefinition> GetDefinitions()
        => _definitions.Values.ToList().AsReadOnly();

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
        //var rules = new TerrainRule[Definitions.Count];
        var count = 0;
        var min = new int[Definitions.Count];
        var max = new int[Definitions.Count];

        foreach (var def in Definitions)
        {
            if (!def.HasRule)
                continue;

            min[count] = (int)def.TerrainRule.Min;
            max[count] = (int)def.TerrainRule.Max;
            count++;
        }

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
            min[j + 1] = keyMax;
        }
    }
}

// Grass 0-40
// Stone 41-100

// Water 0-30
// Grass 25-50
// Stone 51-100


