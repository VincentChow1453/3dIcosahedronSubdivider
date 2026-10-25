using UnityEngine;

public class MapTile : MonoBehaviour
{
    public Mesh mesh;
    public bool pentagon;
    public MapTile[] neighbors;
    public float Longitude{get=>0;} //temp value for now
    public float Latitude{get=>0;}   //temp value for now
    public Vector3 centerPosition;
    public void SetNeighbors(MapTile[] newNeighbors){
        
    }
}
