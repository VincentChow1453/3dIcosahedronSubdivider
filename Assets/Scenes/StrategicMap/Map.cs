using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

//The generated globe: owns every tile and answers globe-wide queries. Lives on the Globe GameObject built by GlobeGenerator.
public class Map : MonoBehaviour
{
    public Mesh planetMesh;
    public MapTile[] tiles;//set in TileConsolidator.
    //public List<Vector3> vertices;
    //public List<int> triangles;
    public int numTiles;
    public float radius;
    public List<Region> regions;//source: StrategicMap.md
    private const int numBiomes=2;
    private const int numRegions=2;
    void Start()
    {
    }
    public void GenerateMap()
    {
        
    }
    private void GenerateBiomes()
    {
        planetMesh.subMeshCount=numBiomes;
    }
}
