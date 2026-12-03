# Environment Split
- TileDefinitionRegistry - Describes visual definition of tiles
- TerrainDefinition - Describes ONE type of terrain
- TerrainRule - Describes conditions for the generation
- Terrain - Central registry, where everything should meet

### New API Design 3

```
Terrain terrain = new();

// Create two terrain definitions

TerrainDefinition grass = terrain.Add(TerrainType.Grass);
TerrainDefinition stone = terrain.Add(TerrainType.Stone);

// Add tiles to definitions (variants) - first for grass then for stone

grass.AddTile("grass_01", "Terrain/Grass/grass_01.png");
grass.AddTile("grass_02", "Terrain/Grass/grass_02.png");
grass.AddTile("grass_03", "Terrain/Grass/grass_03.png");

stone.AddTile("stone_01", "Terrain/Stone/stone_01.png");
stone.AddTile("stone_02", ".../.../stone_02.png);

// Defines when/where the terrain definitions can be generated.

terrain.AddRule(grass, 30, 60); // Grass
terrain.AddRule(stone, 61, 100); // Stone
```

## The workflow
My idea of the whole terrain generation will be approached with a few steps:
1. Create instance of terrain
2. Create a definitions which will act as a "group" of tiles, it will essentialy tell that this is the definition of all grass tiles
3. Adding variations/tiles, tile is a **key** and **texture** path
4. Define the rules 

This will be in the exact steps every time, later versions will add limits for height and how slope will be things and a lot more later

# The foundation
The idea is that we will have multiple things that represents tiles
1. TileId -> This will be just identificator for the tile
2. TileDefinition -> This will describe what the Tile is, contains Key and Texture (string)
3. Tile -> Represents a tile placed in the world (more lightweight than describing the whole Tileid & TileDef)
4. TerrainDefinition -> Contains Group of tiles


## Terrain
This will be the whole core of the entire terrain presset creation, it will contain methods that will be leading into other classes for example

## TerrainDefinition
I got really lost in all of this however, we should now only have the ability to create and add tiles only trough TerrainDefinition, it will be associated to the each TerrainDefinition, for each TerrainDefinition there is stored also TileRegistry, so we will have multiple small registries, now all we got to do is think trough how I will associate the rules with it. 

### New API design 4
```
TerrainDefinitions[] _definitions = new();


TerrainDefinition grass = terrain.CreateDefinition("Grass");
TerrainDefinition stone = terrain.CreateDefinition("Stone", TileDefinition, );


grass.AddTile()
```