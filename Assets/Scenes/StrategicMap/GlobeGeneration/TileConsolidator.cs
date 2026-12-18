using System.Collections.Generic; 
using UnityEngine; 

class TileConsolidator
{
    //Creates a maptile for every vertex. Every vertex becomes the central point for the mapTile, and the centerpoints of the triangles surrounding a mapTile
    //become the mapTile's corners. Store these mapTiles in newMap, then, call CreateMapMesh to create a mesh for the map
    public static void Consolidate(GeodesicPolyhedron tempGlobe, Map newMap)
    {
        newMap.radius=tempGlobe.radius;

        //Create the MapTiles. Their indices correspond to the index of their center vertex in tempGlobe's vertices list.
        newMap.numTiles=tempGlobe.vertices.Count;
        newMap.tiles=new MapTile[newMap.numTiles];
        for(int i=0; i<12; i++) {//pentagons
            newMap.tiles[i]=new MapTile(tempGlobe.vertices[i], true, newMap);
        }
        for(int i=12; i < newMap.numTiles; i++) {//hexagons
            newMap.tiles[i]=new MapTile(tempGlobe.vertices[i],false, newMap);
        }

        //Go to every triangle. For each triangle, go to each vertex. For each vertex, get the corresponding MapTile
        //Then, make all of the maptiles neighbors if they aren't already. Then, add the triangle's
        //centerpoint to each tile's corners list.
        for(int i=0; i < tempGlobe.triangles.Count; i+=3)
        {
            MapTile tile1=newMap.tiles[tempGlobe.triangles[i]];
            MapTile tile2=newMap.tiles[tempGlobe.triangles[i+1]];
            MapTile tile3=newMap.tiles[tempGlobe.triangles[i+2]];
            MakeNeighbors(tile1, tile2, tile3);
            Vector3 triangleCenterPoint=((tempGlobe.vertices[tempGlobe.triangles[i]]+tempGlobe.vertices[tempGlobe.triangles[i+1]]+tempGlobe.vertices[tempGlobe.triangles[i+2]])/3).normalized*newMap.radius;
            tile1.corners.Add(triangleCenterPoint);
            tile2.corners.Add(triangleCenterPoint);
            tile3.corners.Add(triangleCenterPoint);
        }

        //The center vertex of a tile is normally raised up, meaning a tile isn't flat like it should be.
        //By setting the center to be the average of all of the corner vertices, we flatten out the tile.
        for(int i=0; i < newMap.numTiles; i++)
        {
            newMap.tiles[i].center=newMap.tiles[i].corners[0];
            for(int j = 1; j < newMap.tiles[i].corners.Count; j++)
            {
                newMap.tiles[i].center+=newMap.tiles[i].corners[j];
            }
            newMap.tiles[i].center/=newMap.tiles[i].corners.Count; 
        }
         
        newMap.planetMesh=CreateMapMesh(newMap);
    }
    private static void MakeNeighbors(MapTile tile1, MapTile tile2, MapTile tile3)
    {
        if(!tile1.neighbors.Contains(tile2)) tile1.neighbors.Add(tile2);
        if(!tile1.neighbors.Contains(tile3)) tile1.neighbors.Add(tile3);
        if(!tile2.neighbors.Contains(tile1)) tile2.neighbors.Add(tile1);
        if(!tile2.neighbors.Contains(tile3)) tile2.neighbors.Add(tile3);
        if(!tile3.neighbors.Contains(tile1)) tile3.neighbors.Add(tile1);
        if(!tile3.neighbors.Contains(tile2)) tile3.neighbors.Add(tile2);
    }

    //OLD VERSION: shares corner vertices between tiles using a hash map.
    ////Creates a list of vertices and triangles from all of the maptiles' corners, creates a mesh from them to return.
    //private static Mesh CreateMapMesh(Map map)
    //{
    //    Dictionary<Vector3, int> vertexIndexHashMap = new Dictionary<Vector3, int>();//Simply iterating through the mapTiles will create duplicate vertices, so I need a hashmap
    //    List<Vector3> newVertices = new List<Vector3>();
    //    List<int> newTriangles = new List<int>();                                    //Simply iterating through the mapTiles will not create duplicate triangles though
    //    for(int i = 0; i < map.numTiles; i++)//iterate through every map tile
    //    {                                    //All index variables refer to the index in newVertices
    //        SortCornersAndNeighbors(map.tiles[i]);//Sorted corners are needed to make the triangles; sorted neighbors are needed to know which tile is across each edge
    //        MapTile currTile=map.tiles[i];
    //
    //        int centerIndex=newVertices.Count;
    //        newVertices.Add(currTile.center);//Every center vertex is going to be unique, so no need to check on the hash table
    //
    //        int[] cornerIndices = new int[currTile.corners.Count];
    //        for(int j=0; j < currTile.corners.Count; j++)
    //        {
    //            Vector3 corner=currTile.corners[j];
    //            if(!vertexIndexHashMap.TryGetValue(corner, out cornerIndices[j]))
    //            {
    //                cornerIndices[j]=newVertices.Count;
    //                vertexIndexHashMap.Add(corner, cornerIndices[j]);
    //                newVertices.Add(corner);
    //            }
    //        }
    //        for(int j=0;j<currTile.corners.Count; j++)
    //        {
    //            newTriangles.Add(centerIndex);
    //            newTriangles.Add(cornerIndices[j]);
    //            newTriangles.Add(cornerIndices[(j+1)%currTile.corners.Count]);
    //        }
    //    }
    //    Mesh newMesh=new Mesh();
    //    newMesh.Clear();
    //    newMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;//32 bit indices so the mesh can have more triangles (more subdivides)
    //    newMesh.vertices=newVertices.ToArray();
    //    newMesh.triangles=newTriangles.ToArray();
    //    newMesh.RecalculateNormals();
    //    newMesh.RecalculateBounds();
    //    return newMesh;
    //
    //}

    //Creates the map mesh with NO shared vertices: every fan triangle of every tile gets its own 3 vertices,
    //so each triangle can carry its own per-vertex data (e.g. border flags in uv2).
    //Layout: tile i's vertices are one contiguous block starting at tile.firstVertexIndex.
    //Fan triangle j of a tile uses vertices firstVertexIndex + 3j (center), +1 (corner j), +2 (corner j+1),
    //and faces neighbors[j].
    private static Mesh CreateMapMesh(Map map)
    {
        List<Vector3> newVertices = new List<Vector3>();
        List<int> newTriangles = new List<int>();
        for(int i = 0; i < map.numTiles; i++)//iterate through every map tile
        {
            SortCornersAndNeighbors(map.tiles[i]);//Sorted corners are needed to make the triangles; sorted neighbors are needed to know which tile is across each edge
            MapTile currTile=map.tiles[i];
            currTile.firstVertexIndex=newVertices.Count;

            int n=currTile.corners.Count;
            for(int j=0; j < n; j++)
            {
                //Since no vertices are shared, each vertex's index is just its position in newVertices,
                //and the triangle list is simply 0,1,2,3,4,5,...
                newTriangles.Add(newVertices.Count);
                newVertices.Add(currTile.center);
                newTriangles.Add(newVertices.Count);
                newVertices.Add(currTile.corners[j]);
                newTriangles.Add(newVertices.Count);
                newVertices.Add(currTile.corners[(j+1)%n]);
            }
        }
        Mesh newMesh=new Mesh();
        newMesh.Clear();
        newMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;//32 bit indices so the mesh can have more vertices (more subdivides)
        newMesh.vertices=newVertices.ToArray();
        newMesh.triangles=newTriangles.ToArray();
        newMesh.RecalculateNormals();
        newMesh.RecalculateBounds();
        return newMesh;
    }
    //Sorts the corners so they go in order around the center, then reorders neighbors so that
    //neighbors[j] is the tile across the edge from corners[j] to corners[j+1].
    private static void SortCornersAndNeighbors(MapTile tile)
    {
        Vector3 normal = tile.center.normalized;
        Vector3 reference = tile.corners[0] - tile.center;
        tile.corners.Sort((p, q) =>
            Vector3.SignedAngle(reference, p - tile.center, normal)
                .CompareTo(Vector3.SignedAngle(reference, q - tile.center, normal)));

        //Two adjacent tiles share exactly two corners: the two ends of the edge between them.
        //The corner Vector3s are identical in both tiles' lists (they were added from the same variable), so exact comparison is safe.
        int n = tile.corners.Count;
        List<MapTile> sortedNeighbors = new List<MapTile>(n);
        for(int j = 0; j < n; j++)
        {
            Vector3 a = tile.corners[j];
            Vector3 b = tile.corners[(j+1)%n];
            sortedNeighbors.Add(tile.neighbors.Find(neighbor => neighbor.corners.Contains(a) && neighbor.corners.Contains(b)));
        }
        tile.neighbors = sortedNeighbors;
    }

}