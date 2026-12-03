namespace MiniEngine.Environment;

public sealed class TileRegistry
{
    private readonly List<TileDefinition> _definitions = [];
    private readonly Dictionary<string, TileId> _mappedDefinitions = new();

    public int Count => _definitions.Count;

    internal TileId Register(TileDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition.Name);
        ArgumentNullException.ThrowIfNull(definition.Texture);

        if (_mappedDefinitions.ContainsKey(definition.Name))
            throw new ArgumentException($"Tile definition '{definition.Name} is already registered.'");

        if (_definitions.Count >= ushort.MaxValue)
            throw new InvalidOperationException($"Tile definition registry is full. Max count is {ushort.MaxValue}.");

        var id = new TileId((ushort)(_definitions.Count + 1));

        _definitions.Add(definition);
        _mappedDefinitions.Add(definition.Name, id);

        return id;
    }

    public TileDefinition Get(TileId id)
    {
        if (!id.IsValid)
            throw new ArgumentException($"Tile definition id '{id.Value}' is invalid.");

        var index = id.Value - 1;

        if (index >= _definitions.Count)
            throw new ArgumentException($"Tile definition id '{id.Value}' is not registered.");

        return _definitions[index];
    } 

    public TileDefinition Get(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (TryGet(key, out var definition))
            return definition;

        throw new ArgumentException($"Tile definition '{key}' is not registered.");
    }

    public bool TryGet(TileId id, out TileDefinition definition)
    {
        if (!id.IsValid || id.Value > _definitions.Count)
        {
            definition = default;
            return false;
        }

        definition = _definitions[id.Value - 1];
        return true;
    }

    public bool TryGet(string key, out TileDefinition definition)
    {
        if (TryGetId(key, out var id))
            return TryGet(id, out definition);

        definition = default;
        return false;
    }

    public bool TryGetId(string key, out TileId id)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (_mappedDefinitions.TryGetValue(key, out id))
            return true;

        id = default;
        return false;
    }
}