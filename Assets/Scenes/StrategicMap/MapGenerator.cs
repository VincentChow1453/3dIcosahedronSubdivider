using System.Collections.Generic;
using UnityEngine;

class MapGenerator : MonoBehaviour
{
    IcosahedronSubdivider subdivider;
    TileConsolidator consolidator;
    GeodesicPolyhedron tempGlobe;
    [SerializeField] int subdivides;
    [SerializeField] float radius=10f;
    [SerializeField] float defaultHexEdgeLength=1f;//Every hex should have this length. Pentagons and hexes neighboring the pentagons should have different lengths.
    [SerializeField, Range(0f, 0.5f)] float tile_gap=0.05f;//fraction of each tile shrunk toward its center so borders are visible
    [SerializeField] Material tile_material;
    [SerializeField] Material pentagon_material;

    Map map;
    public Map Map=>map;

    void Start()
    {
        tempGlobe=IcosahedronGenerator.Generate(radius);
        tempGlobe=IcosahedronSubdivider.Subdivide(tempGlobe, subdivides);
        Mesh mesh=new Mesh();
        mesh.Clear();
        mesh.vertices=tempGlobe.vertices.ToArray();
        mesh.triangles=tempGlobe.triangles.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        MeshFilter meshfilter = GetComponent<MeshFilter>();
        meshfilter.mesh=mesh;
        MeshCollider meshCollider =GetComponent<MeshCollider>();
        meshCollider.sharedMesh=mesh;
        
        //Generate(subdivides);
    }

    /*
    //Builds a Goldberg polyhedron GP(m,n): 12 pentagons and 10*(m*m+m*n+n*n)-10 hexagons.
    public Map Generate(int subdivides)//m and n dictate where a pentagon's neighbors are in relation to it. To reach the neighbor, go m tiles in a direction, turn 60 degrees left, and go n more tiles.
    {//m and n therefore also dictate the size of the globe.
        
    }*/

}
