//A modifier on a single tile. A tile can have none, one, or many features.
public abstract class Feature
{
    public abstract string Name { get; }//source: StrategicMap.md, TileGeneration.md. Each subclass has its own name.
    private GlobeTile parentTile;//source: StrategicMap.md, TileGeneration.md
}
