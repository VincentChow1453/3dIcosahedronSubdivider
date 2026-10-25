using UnityEngine;

//The generated globe: owns every tile and answers globe-wide queries. Lives on the Globe GameObject built by MapGenerator.
public class Map : MonoBehaviour
{
    public MapTile[] tiles;
    public MapTile northPole;
    public MapTile southPole;
    public int radius;
}
