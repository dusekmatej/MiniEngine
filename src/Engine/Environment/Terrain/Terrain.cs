namespace MiniEngine.Environment;

// TODO: Method for creating new TerrainDefinition - Add()
// TODO: Method for adding tiles to existing TerrainDef - AddTile()
// TODO: Method for adding new TerrainRule - AddRule()

/// <summary>
/// This is summary for what to do tomorrow, so I know where to pick things up,
/// I found issue with this current design, we need to modify the method for adding new TerrainDefinition,
/// because we just send it TileId, which we do not have yet, it should be created inside of this class, so we need to redesign the method
/// My current view of this situation is that we will pass to the Terrain.Add() method all the things required for creation of new tile
/// that means we will pass it name and texture path, or create a dto for this purpose - however maybe pointless
/// 
/// What I will need to do exactly tomorrow is, AddTile() method which will generate ids and add it to the registry
/// AddRule it will be really simple method
/// And bonus implement auto documentation with summaries for this project, because I have been lazy to write docs and this will be really fast way of making it
/// when I'll learn how to do it fast
/// 
/// Also good thing would be to check whether the generation will work after adding this part of architecture, and the most painful
/// stupid and ugly thing is that I will have to unfortunately find a way to make easy control of the height of mountains and other stuff,
/// then ill need to find a way to place variations, which are hidden inside of terraiyndefinition so that will be fun too, current idea maybe add another 
/// layer of perlin for that which would be internal and the intervals would be automatically selected, when user would want to 
/// override there would be a method for that, but I will have to think about it, because I do not want to make it too complicated, 
/// but I also do not want to make it too simple
/// 
/// and im gonna kill myself because I have to remake the whole generation system again after this changed, because it probably won't work with this new system :(
/// </summary>

public class Terrain
{
    private readonly TileRegistry _registry;
    private readonly List<TerrainDefinition> _terrainDefs = [];

    public Terrain()
    {
        _registry = new TileRegistry();

    }

    public TerrainDefinition Add(TerrainType Type, string Name, TileId defaultTile)
    {
        var definition = new TerrainDefinition(Type, Name, defaultTile, _registry);
        _terrainDefs.Add(definition);   

        return definition;
    }

    public AddTile(string name, string texturePath)
    {
        
    }
}