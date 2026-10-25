using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.UIElements;
using Unity.VisualScripting;
class IcosahedronSubdivider
{
    public static GeodesicPolyhedron Subdivide(GeodesicPolyhedron globe, int numSubdivides)
    {

        if(globe.triangles.Count%3!=0) throw new ArgumentException("globe", "The globe's triangles vector's size isn't divisible by 3");
        if(numSubdivides==0) return globe;
        List<Vector3> newVertices=new List<Vector3>();
        List<int> newTriangles=new List<int>();
        //1 subdivide
        for(int i=0; i < globe.triangles.Count; i+=3)
        {//This could be simplified, but I'm keeping it this way for ease of reading.
            Vector3 topVertex=globe.vertices[globe.triangles[i]];
            Vector3 botRightVertex=globe.vertices[globe.triangles[i+1]];
            Vector3 botLeftVertex=globe.vertices[globe.triangles[i+2]];
            Vector3 midRightVertex=(topVertex+botRightVertex)/2;
            Vector3 midLeftVertex=(topVertex+botLeftVertex)/2;
            Vector3 botMidVertex=(botLeftVertex+botRightVertex)/2;
            Vector3[] currVertices=                            {topVertex, midRightVertex, botRightVertex, botMidVertex, botLeftVertex, midLeftVertex};
            //these will be added to newVertices at indices    {2*i,       2*i+1,          2*i+2,          2*i+3,        2*i+4,         2*i+5}
            NormalizeNewVertices(currVertices, globe.radius);
            newVertices.AddRange(currVertices);
            //I need to add 4 triangles: 
            //  topVertex, midRightVertex, midLeftVertex;
            //  midRightVertex, botMidVertex, midLeftVertex;
            //  midRightVertex, botRightVertex, botMidVertex;
            // midLeftVertex, botMidVertex, botLeftVertex
            newTriangles.AddRange(new int[] {2*i, 2*i+1, 2*i+5, 
                                             2*i+1, 2*i+3, 2*i+5,
                                             2*i+1, 2*i+2, 2*i+3,
                                             2*i+5, 2*i+3, 2*i+4});

        }
        globe.vertices.Clear();
        globe.triangles.Clear();
        globe.vertices=newVertices;
        globe.triangles=newTriangles;
        return Subdivide(globe, numSubdivides-1);
    }
    private static void NormalizeNewVertices(Vector3[] vertices, float radius)
    {//topVertex(index=0), botRightVertex(Index=2), botLeftVertex(index=4) don't need to be changed.
    //We just need to change indices 1, 3, 5. Essentially, I'm just setting their magnitudes to the radius
        for(int i = 1; i < 6; i += 2)
        {
            vertices[i]=Vector3.Normalize(vertices[i])*radius;
        }
    }
}