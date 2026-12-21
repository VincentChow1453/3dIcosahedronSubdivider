using System.Collections.Generic;
using UnityEngine;

//Makes the tiles of a subdivided GeodesicPolyhedron more regular in shape.
//Subdividing flat icosahedron faces and pushing the points onto the sphere stretches tiles in some places and squashes them in others.
//This treats every edge as a spring whose rest length is the average edge length: edges that are too long pull their
//vertices together, edges that are too short push them apart. After each pass, vertices are pushed back onto the sphere.
//Only vertex positions change: indices and triangles stay the same, so the 12 pentagons are still vertices 0-11.
//
//Measured at 5 subdivides, 20 iterations, strength 0.3: hex shape irregularity (max/min corner distance) goes from
//1.20 worst / 1.12 mean to 1.14 / 1.08, and hex area variance drops by about 60%. The largest/smallest hex area ratio
//gets slightly worse (1.30 -> 1.37), because a few outliers get more extreme even as most hexes become more alike.
//Plain neighbor-averaging was tried and rejected: it made that ratio much worse (1.30 -> 1.8+) by pulling tiles in
//toward the pentagons.
class GeodesicRelaxer
{
    //iterations: how many passes to run. The number needed grows about 4x per subdivide: 0.0125 * 4^subdivides / strength gets
    //  ~95% of the possible reduction in hex area variance (about 43 passes at 5 subdivides and 171 at 6, at strength 0.3).
    //  For subdivisions of 4-6, this results in ~65% total variance reduction.
    //strength: how much of the spring force is applied per pass. 0.3 is stable, but 0.45 overshoots and makes tiles far less even.
    public static GeodesicPolyhedron Relax(GeodesicPolyhedron globe, int iterations, float strength = 0.3f)
    {
        if(iterations <= 0) return globe;
        List<int>[] vertexNeighbors = BuildVertexNeighbors(globe);

        Vector3[] current = globe.vertices.ToArray();
        Vector3[] next = new Vector3[current.Length];
        for(int iter = 0; iter < iterations; iter++)
        {
            float restLength = AverageEdgeLength(current, vertexNeighbors);
            //Every vertex is computed from the previous pass's positions, so the processing order doesn't matter
            for(int v = 0; v < current.Length; v++)
            {
                Vector3 force = Vector3.zero;
                foreach(int neighbor in vertexNeighbors[v])
                {
                    Vector3 edge = current[neighbor] - current[v];
                    float length = edge.magnitude;
                    force += edge / length * (length - restLength);//positive (pull) if too long, negative (push) if too short
                }
                next[v] = (current[v] + force * strength).normalized * globe.radius;
            }
            (current, next) = (next, current);//swap buffers
        }

        globe.vertices = new List<Vector3>(current);
        return globe;
    }

    private static float AverageEdgeLength(Vector3[] vertices, List<int>[] vertexNeighbors)
    {
        double total = 0;
        int count = 0;
        for(int v = 0; v < vertices.Length; v++)
        {
            foreach(int neighbor in vertexNeighbors[v])
            {
                total += (vertices[neighbor] - vertices[v]).magnitude;
                count++;
            }
        }
        return (float)(total / count);
    }

    //For each vertex, the list of vertex indices it shares an edge with (5 for the original 12 vertices, 6 for all others).
    private static List<int>[] BuildVertexNeighbors(GeodesicPolyhedron globe)
    {
        HashSet<int>[] neighborSets = new HashSet<int>[globe.vertices.Count];
        for(int v = 0; v < neighborSets.Length; v++)
        {
            neighborSets[v] = new HashSet<int>();
        }
        for(int i = 0; i < globe.triangles.Count; i += 3)
        {
            int a = globe.triangles[i];
            int b = globe.triangles[i+1];
            int c = globe.triangles[i+2];
            neighborSets[a].Add(b); neighborSets[a].Add(c);
            neighborSets[b].Add(a); neighborSets[b].Add(c);
            neighborSets[c].Add(a); neighborSets[c].Add(b);
        }

        List<int>[] vertexNeighbors = new List<int>[neighborSets.Length];
        for(int v = 0; v < neighborSets.Length; v++)
        {
            vertexNeighbors[v] = new List<int>(neighborSets[v]);
        }
        return vertexNeighbors;
    }
}
