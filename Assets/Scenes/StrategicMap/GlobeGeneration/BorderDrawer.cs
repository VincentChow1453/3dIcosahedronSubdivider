using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
public enum MapMode
{
    Default//Every edge is made a border
}
public static class BorderDrawer
{
    public static void DrawBorders(Globe currGlobe,MapMode mode){
        int numTiles=currGlobe.tiles.Length;
        Vector2[] newUv2 = new Vector2[currGlobe.GlobeMesh.vertexCount];
        for(int i=0; i < numTiles; i++)
        {
            GlobeTile currTile=currGlobe.tiles[i];
            for(int j=0; j < currTile.neighbors.Count; j++)
            {
                GlobeTile currNeighbor=currTile.neighbors[j]; 
                //Index j also corresponds to the index of the triangle next to currNeighbor.
                if(IsBorder(currTile, currNeighbor, mode))
                {
                    //currTile.firstVertexIndex+3*j is the index of the corner of the triangle at the center of the globe tile
                    //currTile.firstVertexIndex+3*j+1 and currTile.firstVertexIndex+3*j+2 are the indices of the other corners of the triangle
                    newUv2[currTile.firstVertexIndex+3*j]=new Vector2(0,0);
                    newUv2[currTile.firstVertexIndex+3*j+1]=new Vector2(1,0);
                    newUv2[currTile.firstVertexIndex+3*j+2]=new Vector2(1,0);
                }
                else
                {
                    newUv2[currTile.firstVertexIndex+3*j]=new Vector2(0,0);
                    newUv2[currTile.firstVertexIndex+3*j+1]=new Vector2(0,0);
                    newUv2[currTile.firstVertexIndex+3*j+2]=new Vector2(0,0);
                }
            }
        }
        currGlobe.GlobeMesh.uv2=newUv2;
    }
    private static bool IsBorder(GlobeTile a, GlobeTile b, MapMode mode)
    {
        if(!a.neighbors.Contains(b)){
            throw new Exception("BorderDrawer: IsBorder was called on two tiles which are not neighbors.");
        }
        if (mode == MapMode.Default)
        {
            return true;
        }
        return false;
    } 
}