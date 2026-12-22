using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class MapModeDrawer
{
public static void SetMapMode(Globe globe, int mapMode,Material[] tileMaterials, int numSubmeshes = 10)
    {
        if (mapMode == (int)GlobeManager.MapMode.Biomes)
        {
            numSubmeshes = System.Enum.GetValues(typeof(GlobeManager.BiomesID)).Length;
        }
        Mesh globeMesh=globe.GlobeMesh;
        List<int>[] newTriangles=new List<int>[numSubmeshes];
        for(int i = 0; i < numSubmeshes; i++)
        {
            newTriangles[i]=new List<int>();
        }
        globeMesh.subMeshCount=numSubmeshes;
        for(int i = 0; i < globe.numTiles; i++)
        {
            GlobeTile currTile=globe.tiles[i]; 
            int submeshIndex=GetSubmeshIndex(globe,currTile,numSubmeshes,mapMode);
            for(int k = 0; k < 3 * currTile.corners.Count; k++)//
            {
                newTriangles[submeshIndex].Add(currTile.firstVertexIndex+k);//
            }  
        }
        for(int i = 0; i < numSubmeshes; i++)
        {
            globeMesh.SetTriangles(newTriangles[i],i);
        }
        globeMesh.RecalculateBounds();
        globe.gameObject.GetComponent<MeshRenderer>().materials=GetMapmodeMaterials(globe,mapMode, numSubmeshes,tileMaterials);
    }
    private static int GetSubmeshIndex(Globe globe, GlobeTile currTile, int numSubmeshes, int mapMode)
    {
        if(mapMode == (int)GlobeManager.MapMode.Biomes)
        {
            return (int)currTile.BiomeID;
        }
        if (mapMode == (int)GlobeManager.MapMode.Latitudes)
        {
            return Mathf.Clamp((int)((currTile.Latitude+90)/180f*numSubmeshes),0, numSubmeshes-1);
        }
        if (mapMode == (int)GlobeManager.MapMode.Longitudes)
        {
            return Mathf.Clamp((int)((currTile.Longitude+180)/360f*numSubmeshes),0,numSubmeshes-1);
        }
        throw new Exception("GetSubmeshIndex was called with an invalid mapMode.");
    } 
    private static Material[] GetMapmodeMaterials(Globe globe, int mapMode, int numSubmeshes,Material[] tileMaterials)
    {
        if(mapMode==(int)GlobeManager.MapMode.Biomes)
        {
            return tileMaterials;
        }
        if(mapMode==(int)GlobeManager.MapMode.Latitudes || mapMode==(int)GlobeManager.MapMode.Longitudes)
        {
            Material[] materials=new Material[numSubmeshes];
            for(int i = 0; i < numSubmeshes; i++)
            {
                materials[i]=tileMaterials[i%2];//currently just alternating between the two materials, just to demonstrate the latitude/longitude differences. Eventually, each latitude/longitude will have its own material.
            }
            return materials;
        }
        throw new Exception("GetMapmodeMaterials was called with an invalid mapMode.");
    }
}
