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
    //Checks that every tile's vertex indices can be found from the tile itself, with no searching.
    //For each tile and each fan triangle j, the expected indices are v = firstVertexIndex + 3j, v+1, v+2. It checks that:
    //  1. firstVertexIndex matches the formula 3 * (i < 12 ? 5i : 6i - 12)
    //  2. the mesh vertices at v, v+1, v+2 are the tile's center, corners[j], corners[j+1]
    //  3. mesh triangle v/3 actually uses the vertices v, v+1, v+2
    //Only failures are logged (up to maxLogged), plus a summary at the end.
    public static void TestPrintMapTileOrdering(Map currMap)
    {
        const int maxLogged = 20;
        //mesh.triangles and mesh.vertices return a fresh copy on every access, so grab them once
        int[] meshTriangles = currMap.planetMesh.triangles;
        Vector3[] meshVertices = currMap.planetMesh.vertices;

        int failures = 0;
        int trianglesChecked = 0;
        for(int i = 0; i < currMap.tiles.Length; i++)
        {
            MapTile tile = currMap.tiles[i];
            int n = tile.corners.Count;

            //1. Stored index vs. formula
            int formulaFirstVertex = 3 * (i < 12 ? 5 * i : 6 * i - 12);
            if(tile.firstVertexIndex != formulaFirstVertex)
            {
                if(failures++ < maxLogged)
                    Debug.LogWarning($"Tile {i}: firstVertexIndex={tile.firstVertexIndex} but formula gives {formulaFirstVertex}");
            }

            for(int j = 0; j < n; j++)
            {
                trianglesChecked++;
                int v = tile.firstVertexIndex + 3 * j;
                if(v + 2 >= meshVertices.Length)
                {
                    if(failures++ < maxLogged)
                        Debug.LogWarning($"Tile {i}, fan triangle {j}: vertex index {v} is out of range ({meshVertices.Length} vertices)");
                    continue;
                }

                //2. Positions at those indices
                bool positionsMatch = meshVertices[v] == tile.center
                    && meshVertices[v + 1] == tile.corners[j]
                    && meshVertices[v + 2] == tile.corners[(j + 1) % n];
                if(!positionsMatch && failures++ < maxLogged)
                {
                    Debug.LogWarning($"Tile {i}, fan triangle {j}: positions at vertices {v}..{v + 2} = " +
                        $"({meshVertices[v]}, {meshVertices[v + 1]}, {meshVertices[v + 2]}), expected " +
                        $"({tile.center}, {tile.corners[j]}, {tile.corners[(j + 1) % n]})");
                }

                //3. The triangle list uses those indices
                bool triangleMatches = meshTriangles[v] == v
                    && meshTriangles[v + 1] == v + 1
                    && meshTriangles[v + 2] == v + 2;
                if(!triangleMatches && failures++ < maxLogged)
                {
                    Debug.LogWarning($"Tile {i}, fan triangle {j}: mesh triangle {v / 3} uses vertices " +
                        $"({meshTriangles[v]}, {meshTriangles[v + 1]}, {meshTriangles[v + 2]}), expected ({v}, {v + 1}, {v + 2})");
                }
            }
        }
        Debug.Log($"TestPrintMapTileOrdering: checked {currMap.tiles.Length} tiles / {trianglesChecked} triangles, {failures} failures.");
    }
    public static void DrawBorders(Map currMap,MapMode mode){
        int numTiles=currMap.tiles.Length;
        Vector2[] newUv2 = new Vector2[currMap.planetMesh.vertexCount];
        for(int i=0; i < numTiles; i++)
        {
            MapTile currTile=currMap.tiles[i];
            for(int j=0; j < currTile.neighbors.Count; j++)
            {
                MapTile currNeighbor=currTile.neighbors[j]; 
                //Index j also corresponds to the index of the triangle next to currNeighbor.
                if(IsBorder(currTile, currNeighbor, mode))
                {
                    //currTile.firstVertexIndex+3*j is the index of the corner of the triangle at the center of the maptile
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
        currMap.planetMesh.uv2=newUv2;
    }
    private static bool IsBorder(MapTile a, MapTile b, MapMode mode)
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