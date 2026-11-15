using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class MapTile
{
    Map map;
    public Vector3 center;
    public List<Vector3> corners;
    public bool pentagon;
    public List<MapTile> neighbors;
    public float Latitude{get=>math.degrees(math.asin(center.y/map.radius));}       //y=rsin(theta)
    public float Longitude{get=>math.degrees(math.atan2(center.x,center.z));}       //tan(theta)=(z/x)
    public void SetNeighbors(MapTile[] newNeighbors){
        
    }
    public MapTile(Vector3 newCenter, bool isPentagon, Map newMap)
    {
        center=newCenter;
        pentagon=isPentagon;
        map=newMap;
        neighbors=new List<MapTile>();
        corners = new List<Vector3>();
    }
}
