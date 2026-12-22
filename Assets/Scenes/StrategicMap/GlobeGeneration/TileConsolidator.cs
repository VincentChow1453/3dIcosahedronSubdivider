using System.Collections.Generic; 
using UnityEngine; 

class TileConsolidator
{
    //Creates a globe tile for every vertex. Every vertex becomes the central point for the corresponding globeTile, and the centerpoints of the triangles 
    //surrounding a globeTile become the globeTile's corners. Store these globeTiles in newGlobe, then, call CreateGlobeMesh to create a mesh for the globe
    public static void Consolidate(GeodesicPolyhedron tempPolyhedron, Globe newGlobe)
    {
        newGlobe.radius=tempPolyhedron.radius;

        //Create a GlobeTile for every vertex in the polyhedron. The first 12 are pentagons, the rest are hexagons.
        //Every vertex becomes the center of its GlobeTile.
        newGlobe.numTiles=tempPolyhedron.vertices.Count;
        newGlobe.tiles=new GlobeTile[newGlobe.numTiles];
        for(int i=0; i<12; i++) {//pentagons
            newGlobe.tiles[i]=new GlobeTile(tempPolyhedron.vertices[i], true, newGlobe);
        }
        for(int i=12; i < newGlobe.numTiles; i++) {//hexagons
            newGlobe.tiles[i]=new GlobeTile(tempPolyhedron.vertices[i],false, newGlobe);
        }

        //Creates the vertices of every tile, and sets the neighbors of every tile by:
        //Going to every triangle. For each triangle, its vertices are the centers of a GlobeTile.
        //  The triangle's vertices are stored as indices within the triangle. These indices are the same as the indices for the corresponding GlobeTiles.
        //Get the GlobeTile for each of the triangle's vertices, and if they aren't already neighbors, make them neighbors. 
        //Find the centerpoint of the triangle. This centerpoint will become a corner of each of the three GlobeTiles that share this triangle. Each GlobeTile will have 5-6 corners.
        //These corners will make up the vertices of the new mesh.
        for(int i=0; i < tempPolyhedron.triangles.Count; i+=3)
        {
            GlobeTile tile1=newGlobe.tiles[tempPolyhedron.triangles[i]];
            GlobeTile tile2=newGlobe.tiles[tempPolyhedron.triangles[i+1]];
            GlobeTile tile3=newGlobe.tiles[tempPolyhedron.triangles[i+2]];
            MakeNeighbors(tile1, tile2, tile3);
            Vector3 triangleCenterPoint=((tempPolyhedron.vertices[tempPolyhedron.triangles[i]]+tempPolyhedron.vertices[tempPolyhedron.triangles[i+1]]+tempPolyhedron.vertices[tempPolyhedron.triangles[i+2]])/3).normalized*newGlobe.radius;
            tile1.corners.Add(triangleCenterPoint);
            tile2.corners.Add(triangleCenterPoint);
            tile3.corners.Add(triangleCenterPoint);
        }

        //The center vertex of a tile is normally raised up, meaning a tile isn't flat like it should be.
        //By setting the center to be the average of all of the corner vertices, we flatten out the tile.
        for(int i=0; i < newGlobe.numTiles; i++)
        {
            newGlobe.tiles[i].center=newGlobe.tiles[i].corners[0];
            for(int j = 1; j < newGlobe.tiles[i].corners.Count; j++)
            {
                newGlobe.tiles[i].center+=newGlobe.tiles[i].corners[j];
            }
            newGlobe.tiles[i].center/=newGlobe.tiles[i].corners.Count; 
        }
         
        newGlobe.GlobeMesh=CreateGlobeMesh(newGlobe);
    }
    private static void MakeNeighbors(GlobeTile tile1, GlobeTile tile2, GlobeTile tile3)
    {
        if(!tile1.neighbors.Contains(tile2)) tile1.neighbors.Add(tile2);
        if(!tile1.neighbors.Contains(tile3)) tile1.neighbors.Add(tile3);
        if(!tile2.neighbors.Contains(tile1)) tile2.neighbors.Add(tile1);
        if(!tile2.neighbors.Contains(tile3)) tile2.neighbors.Add(tile3);
        if(!tile3.neighbors.Contains(tile1)) tile3.neighbors.Add(tile1);
        if(!tile3.neighbors.Contains(tile2)) tile3.neighbors.Add(tile2);
    } 

    //Creates a list of vertices and triangles from all of the globe tiles' corners, creates a mesh from them to return.
    private static Mesh CreateGlobeMesh(Globe globe)
    {
        List<Vector3> newVertices = new List<Vector3>();
        List<int> newTriangles = new List<int>();
        for(int i = 0; i < globe.numTiles; i++)//iterate through every globe tile
        {
            SortCornersAndNeighbors(globe.tiles[i]);//Sorted corners are needed to make the triangles; sorted neighbors are needed to know which tile is across each edge
            GlobeTile currTile=globe.tiles[i];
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
    private static void SortCornersAndNeighbors(GlobeTile tile)
    {
        Vector3 normal = tile.center.normalized;
        Vector3 reference = tile.corners[0] - tile.center;
        tile.corners.Sort((p, q) =>
            Vector3.SignedAngle(reference, p - tile.center, normal)
                .CompareTo(Vector3.SignedAngle(reference, q - tile.center, normal)));

        //Two adjacent tiles share exactly two corners: the two ends of the edge between them.
        //The corner Vector3s are identical in both tiles' lists (they were added from the same variable), so exact comparison is safe.
        int n = tile.corners.Count;
        List<GlobeTile> sortedNeighbors = new List<GlobeTile>(n);
        for(int j = 0; j < n; j++)
        {
            Vector3 a = tile.corners[j];
            Vector3 b = tile.corners[(j+1)%n];
            sortedNeighbors.Add(tile.neighbors.Find(neighbor => neighbor.corners.Contains(a) && neighbor.corners.Contains(b)));
        }
        tile.neighbors = sortedNeighbors;
    }

}