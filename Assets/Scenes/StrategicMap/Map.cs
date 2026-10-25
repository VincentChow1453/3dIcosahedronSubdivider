using System.Collections.Generic;
using UnityEngine;

//The generated globe: owns every tile and answers globe-wide queries. Lives on the Globe GameObject built by MapGenerator.
public class Map : MonoBehaviour
{
    public Mesh planetMesh;
    public MapTile[] tiles;
    //public List<Vector3> vertices;
    //public List<int> triangles;
    public int numTiles;
    public float radius;
    void Start()
    {
    }
}
