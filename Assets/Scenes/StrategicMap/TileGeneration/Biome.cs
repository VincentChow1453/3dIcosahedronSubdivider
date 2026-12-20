using UnityEngine;

//Each tile has exactly one biome, inherited from its region.
public abstract class Biome
{
    public abstract string Name { get; }//source: StrategicMap.md, TileGeneration.md. Each subclass has its own name.
    public Globe globe;//source: StrategicMap.md, TileGeneration.md
    public Mesh mesh;//source: TileGeneration.md. The mesh of the globe.
    public int submeshIndex;//source: TileGeneration.md. Each biome has its own submesh within mesh, so they can have unique appearances.
}
