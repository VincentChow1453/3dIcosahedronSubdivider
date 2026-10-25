using System.Collections.Generic;
using UnityEngine;


class GeodesicPolyhedron//This class is basically just a storage class.
{
    //public Vector3 center;    //The globe is always just gonna be created at (0,0,0), so its not really needed
    public float radius;
    public List<Vector3> vertices;//The original 12 are always in indices 0-11
    public List<int> triangles;
    public GeodesicPolyhedron(float newRadius)
    {
        vertices=new List<Vector3>();
        triangles = new List<int>();
        radius=newRadius;
    }
}