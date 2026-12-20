using System.Collections.Generic;

//A contiguous group of globe tiles that share a single biome.
public class Region
{
    public List<GlobeTile> GlobeTiles;//source: StrategicMap.md, TileGeneration.md
    public Biome regionBiome;//source: StrategicMap.md, TileGeneration.md
    public string name;//source: StrategicMap.md, TileGeneration.md
}
