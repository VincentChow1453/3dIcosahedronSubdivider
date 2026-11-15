using UnityEngine;
using System.Collections.Generic;
using System;
class IcosahedronSubdivider
{
    public static GeodesicPolyhedron Subdivide(GeodesicPolyhedron globe, int numSubdivides)
    {
        Dictionary<(int, int), int> midpointHashTable=new Dictionary<(int, int), int>();//The hashtable takes two vertex indices as a key and stores/returns the index of the vertex in between them.
        if(globe.triangles.Count%3!=0) throw new ArgumentException("globe", "The globe's triangles vector's size isn't divisible by 3");
        if(numSubdivides==0) return globe;
        List<Vector3> newVertices=new List<Vector3>(globe.vertices);
        List<int> newTriangles=new List<int>();
        //1 subdivide
        for(int i=0; i < globe.triangles.Count; i+=3)
        { 
            //indices
            int topVertex=globe.triangles[i];
            int botRightVertex=globe.triangles[i+1];
            int botLeftVertex=globe.triangles[i+2];
            int midRightVertex=GetMidpointIndex(topVertex, botRightVertex, newVertices, midpointHashTable, globe.radius);
            int midLeftVertex=GetMidpointIndex(topVertex, botLeftVertex, newVertices, midpointHashTable, globe.radius);
            int botMidVertex=GetMidpointIndex(botLeftVertex, botRightVertex, newVertices, midpointHashTable, globe.radius);
            //I need to add 4 triangles:  
            newTriangles.AddRange(new int[] {topVertex, midRightVertex, midLeftVertex, 
                                             midRightVertex, botMidVertex, midLeftVertex,
                                             midRightVertex, botRightVertex, botMidVertex,
                                             midLeftVertex, botMidVertex, botLeftVertex});

        }
        globe.vertices.Clear();
        globe.triangles.Clear();
        globe.vertices=newVertices;
        globe.triangles=newTriangles;
        return Subdivide(globe, numSubdivides-1);
    }

    //DP, returns the index of the midpoint between these two vertices if it already exists. If it doesn't, then it creates one and returns its index.
    public static int GetMidpointIndex(int a, int b, List<Vector3> newVertices, Dictionary<(int,int),int> hashTable, float radius)
    {
        int index;
        (int, int) key;
        if(a>b) key= (a,b);
        else key=(b,a);
        if (hashTable.TryGetValue(key, out index)){return index;}
        else
        {
            index=newVertices.Count;
            hashTable.Add(key, newVertices.Count);
            newVertices.Add(((newVertices[a]+newVertices[b])/2).normalized*radius);
        }
        return index;
    }
}