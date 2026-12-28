using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class GlobeTile
{
    Globe globe;
    public Vector3 center;//The vertex at the center of the tile
    public List<Vector3> corners;//A globetile has a corner for every triangle surrounding the center vertex.
    public int firstVertexIndex;//The index of the first vertex of this tile in the mesh's vertices list.
                                //Very important, because the vertices list will never change once the globe is generated.
                                //The vertices for every triangle within the tile, can be found immediately after the firstVertexIndex in the same order, even if there are duplicates.
                                //That means firstVertexIndex will always be able to very easily find the triangles of a GlobeTile in the mesh's triangle list.
    public bool pentagon;
    public List<GlobeTile> neighbors;//After TileConsolidator runs, neighbors[j] is the tile across the edge from corners[j] to corners[j+1]
    public float Latitude{get=>math.degrees(math.atan2(center.y, math.sqrt(center.x*center.x+center.z*center.z)));}       //tan(theta)=y/(distance from the y-axis). Doesn't use globe.radius because flattened tile centers sit slightly inside the sphere
    public float Longitude{get=>math.degrees(math.atan2(center.x,center.z));}       //tan(theta)=(z/x)
    public Region parentRegion;//source: StrategicMap.md, TileGeneration.md
    public Biome RegionBiome=>parentRegion?.regionBiome;//source: StrategicMap.md, TileGeneration.md
    internal GlobeManager.BiomesID BiomeID=>pentagon ? GlobeManager.BiomesID.Pentagon : GlobeManager.BiomesID.Hexagon;//Currently a stub: Pentagon (0) for pentagons, Hexagon (1) for hexagons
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
