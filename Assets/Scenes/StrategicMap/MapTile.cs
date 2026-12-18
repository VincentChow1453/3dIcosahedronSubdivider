using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class MapTile
{
    Map map;
    public Vector3 center;
    public List<Vector3> corners;
    public int firstVertexIndex;
    public bool pentagon;
    public List<MapTile> neighbors;//After TileConsolidator runs, neighbors[j] is the tile across the edge from corners[j] to corners[j+1]
    public float Latitude{get=>math.degrees(math.asin(center.y/map.radius));}       //y=rsin(theta)
    public float Longitude{get=>math.degrees(math.atan2(center.x,center.z));}       //tan(theta)=(z/x)
    public Region parentRegion;//source: StrategicMap.md, TileGeneration.md
    public Biome RegionBiome=>parentRegion?.regionBiome;//source: StrategicMap.md, TileGeneration.md
    public Settlement settlementSlot;//source: StrategicMap.md, TileGeneration.md
    public List<Feature> features;//source: StrategicMap.md, TileGeneration.md

    public MapTile(Vector3 newCenter, bool isPentagon, Map newMap)
    {
        center=newCenter;
        pentagon=isPentagon;
        map=newMap;
        neighbors=new List<MapTile>();
        corners = new List<Vector3>();
        features = new List<Feature>();
    }
}
