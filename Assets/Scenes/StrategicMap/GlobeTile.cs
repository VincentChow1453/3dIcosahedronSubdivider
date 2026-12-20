using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class GlobeTile
{
    Globe globe;
    public Vector3 center;
    public List<Vector3> corners;
    public int firstVertexIndex;
    public bool pentagon;
    public List<GlobeTile> neighbors;//After TileConsolidator runs, neighbors[j] is the tile across the edge from corners[j] to corners[j+1]
    public float Latitude{get=>math.degrees(math.asin(center.y/globe.radius));}       //y=rsin(theta)
    public float Longitude{get=>math.degrees(math.atan2(center.x,center.z));}       //tan(theta)=(z/x)
    public Region parentRegion;//source: StrategicMap.md, TileGeneration.md
    public Biome RegionBiome=>parentRegion?.regionBiome;//source: StrategicMap.md, TileGeneration.md
    public Settlement settlementSlot;//source: StrategicMap.md, TileGeneration.md
    public List<Feature> features;//source: StrategicMap.md, TileGeneration.md

    public GlobeTile(Vector3 newCenter, bool isPentagon, Globe newGlobe)
    {
        center=newCenter;
        pentagon=isPentagon;
        globe=newGlobe;
        neighbors=new List<GlobeTile>();
        corners = new List<Vector3>();
        features = new List<Feature>();
    }
}
