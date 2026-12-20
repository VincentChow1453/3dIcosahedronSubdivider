using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

//The generated globe: owns every tile and answers globe-wide queries. Lives on the Planet GameObject built by GlobeManager.
public class Globe : MonoBehaviour
{
    public Mesh GlobeMesh;
    public GlobeTile[] tiles;//set in TileConsolidator.
    //public List<Vector3> vertices;
    //public List<int> triangles;
    public int numTiles;
    public float radius;
    public List<Region> regions;//source: StrategicMap.md
    public int numBiomes;
    public int numRegions;
    void Start()
    {
    } 
}
