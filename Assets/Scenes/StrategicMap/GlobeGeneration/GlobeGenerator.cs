using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

class GlobeGenerator : MonoBehaviour
{
    GeodesicPolyhedron tempGlobe;
    [SerializeField] int subdivides;
    [SerializeField] float radius=10f;
    [SerializeField] Material tile_material;
    [SerializeField] Material pentagon_material;

    Map map;
    public Map Map=>map;

    void Start()
    {
        tempGlobe=IcosahedronGenerator.Generate(radius);
        tempGlobe=GeodesicSubdivider.Subdivide(tempGlobe, subdivides); 
        map=gameObject.GetComponent<Map>();
        TileConsolidator.Consolidate(tempGlobe, map);
        Mesh mesh=map.planetMesh;
        MeshFilter meshfilter = GetComponent<MeshFilter>();
        meshfilter.mesh=mesh;
        MeshCollider meshCollider =GetComponent<MeshCollider>();
        meshCollider.sharedMesh=mesh;
        //BorderDrawer.TestPrintMapTileOrdering(map);
        BorderDrawer.DrawBorders(map, MapMode.Default);
        Debug.Log(map.planetMesh.uv2.Length);
        
        //Generate(subdivides);
    }
}
