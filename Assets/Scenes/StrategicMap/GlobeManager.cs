using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

class GlobeManager : MonoBehaviour
{
    Globe globe;
    public Globe Globe=>globe;
    public static int subdivides=2;                    //set by GlobeSettingsMenu.SetSubdivides, which keeps it in 0-6
    public static float radius=10f;
    [SerializeField, Range(0f, 0.5f)] float relaxStrength=0.3f;//makes tiles more regular; 0 disables relaxation

    [SerializeField] Material hexagon_material;
    [SerializeField] Material pentagon_material;
    public enum BiomesID{Pentagon, Hexagon}//For now, only pentagons and hexes get different materials. Eventually each unique biome will have an enum.
    //private List<Biome> allBiomes; //Will be used once biomes are properly implemented
    public enum MapMode{Biomes, Latitudes, Longitudes}//For now, the MapModes are just for demoing purposes.
    private Material[] tileMaterials;

    void Start()
    {
        tileMaterials=new Material[System.Enum.GetValues(typeof(BiomesID)).Length];//sets tileMaterials to be of a size equal to the number of BiomesID values.
        tileMaterials[(int)BiomesID.Pentagon]=pentagon_material;
        tileMaterials[(int)BiomesID.Hexagon]=hexagon_material;
        RegenerateGlobe(0);
    }
    //Builds the globe from the current settings (subdivides, radius, etc.), replacing the old one if there is one.
    public void RegenerateGlobe(int mapMode, int numBands=10)
    {
        if(globe!=null && globe.GlobeMesh!=null) Destroy(globe.GlobeMesh);//the old mesh isn't cleaned up automatically
        GenerateGlobe();
        SetMapMode(mapMode, numBands);
    }
    public void GenerateGlobe()
    {
        GeodesicPolyhedron tempPolyhedron;
        tempPolyhedron=IcosahedronGenerator.Generate(radius);
        tempPolyhedron=GeodesicSubdivider.Subdivide(tempPolyhedron, subdivides);
        //Each subdivide needs about 4x as many passes. 0.0125 was fitted to reach ~95% of the possible reduction in hex area variance.
        int relaxIterations=relaxStrength>0f ? Mathf.CeilToInt(0.0125f*Mathf.Pow(4, subdivides)/relaxStrength) : 0;
        tempPolyhedron=GeodesicRelaxer.Relax(tempPolyhedron, relaxIterations, relaxStrength);
        globe=gameObject.GetComponent<Globe>();
        TileConsolidator.Consolidate(tempPolyhedron, globe);
        Mesh mesh=globe.GlobeMesh;
        MeshFilter meshfilter = GetComponent<MeshFilter>();
        meshfilter.mesh=mesh;
        MeshCollider meshCollider =GetComponent<MeshCollider>();
        meshCollider.sharedMesh=mesh;
        BorderDrawer.DrawBorders(globe, (int)MapMode.Biomes);        
    }
    public void SetMapMode(int mapMode, int numBands=10)
    {
        if(mapMode==(int)MapMode.Biomes)
        {
            ApplyBiomesToMesh();
        }
        else if(mapMode==(int)MapMode.Latitudes)
        {
            ApplyLatitudesToMesh(numBands);
        }
        else if(mapMode==(int)MapMode.Longitudes)
        {
            ApplyLongitudesToMesh(numBands);//currently hardcoded to 10 longitude divisions.
        }
        else
        {
            throw new Exception("GlobeManager.SetMapMode was called with an invalid mapMode.");
        }
    }
    private void ApplyBiomesToMesh()//currently a stub that creates submeshes just for pentagon and hexagon tiles
    {
        int numBiomes=System.Enum.GetValues(typeof(BiomesID)).Length;
        Mesh globeMesh=globe.GlobeMesh;
        List<int>[] newTriangles=new List<int>[numBiomes];
        for(int i = 0; i < numBiomes; i++)
        {
            newTriangles[i]=new List<int>();
        }
        globeMesh.subMeshCount=numBiomes;
        for(int i = 0; i < globe.numTiles; i++)
        {
            GlobeTile currTile=globe.tiles[i];
            for(int j = 0; j < numBiomes; j++)
            {
                if((int)currTile.BiomeID==j)
                {
                    for(int k = 0; k < 3 * currTile.corners.Count; k++)//
                    {
                        newTriangles[j].Add(currTile.firstVertexIndex+k);//
                    }
                    break;
                }
            }
        }
        for(int i = 0; i < numBiomes; i++)
        {
            globeMesh.SetTriangles(newTriangles[i],i);
        }
        globeMesh.RecalculateNormals();
        globeMesh.RecalculateBounds();
        globe.gameObject.GetComponent<MeshRenderer>().materials=tileMaterials;
    }
    private void ApplyLatitudesToMesh(int numDivisions=10)
    {
        Mesh globeMesh=globe.GlobeMesh;
        List<int>[] newTriangles=new List<int>[numDivisions];
        for(int i = 0; i < numDivisions; i++)
        {
            newTriangles[i]=new List<int>();
        }
        globeMesh.subMeshCount=numDivisions;
        for(int i = 0; i < globe.numTiles; i++)
        {
            GlobeTile currTile=globe.tiles[i];
            for(int j = 0; j < numDivisions; j++)
            {
                if(currTile.Latitude <= -90f+(j+1)*180f/numDivisions)
                {
                    for(int k = 0; k < 3 * currTile.corners.Count; k++)//
                    {
                        newTriangles[j].Add(currTile.firstVertexIndex+k);//
                    }
                    break;
                }
            }
        }
        for(int i = 0; i < numDivisions; i++)
        {
            globeMesh.SetTriangles(newTriangles[i],i);
        }
        globeMesh.RecalculateNormals();
        globeMesh.RecalculateBounds();
        Material[] latitudeMaterials=new Material[numDivisions];
        for(int i = 0; i < numDivisions; i++)
        {
            latitudeMaterials[i]=tileMaterials[i%2];//currently just alternating between the two materials, just to demonstrate the latitude differences. Eventually, each latitude will have its own material.
        }
        globe.gameObject.GetComponent<MeshRenderer>().materials=latitudeMaterials.ToArray();
    }
    private void ApplyLongitudesToMesh(int numDivisions=10)
    {
        Mesh globeMesh=globe.GlobeMesh;
        List<int>[] newTriangles=new List<int>[numDivisions];
        for(int i = 0; i < numDivisions; i++)
        {
            newTriangles[i]=new List<int>();
        }
        globeMesh.subMeshCount=numDivisions;
        for(int i = 0; i < globe.numTiles; i++)
        {
            GlobeTile currTile=globe.tiles[i];
            for(int j = 0; j < numDivisions; j++)
            {
                if(currTile.Longitude <= -180f+(j+1)*360f/numDivisions)
                {
                    for(int k = 0; k < 3 * currTile.corners.Count; k++)//
                    {
                        newTriangles[j].Add(currTile.firstVertexIndex+k);//
                    }
                    break;
                }
            }
        }
        for(int i = 0; i < numDivisions; i++)
        {
            globeMesh.SetTriangles(newTriangles[i],i);
        }
        globeMesh.RecalculateNormals();
        globeMesh.RecalculateBounds();
        Material[] latitudeMaterials=new Material[numDivisions];
        for(int i = 0; i < numDivisions; i++)
        {
            latitudeMaterials[i]=tileMaterials[i%2];//currently just alternating between the two materials, just to demonstrate the longitude differences. Eventually, each latitude will have its own material.
        }
        globe.gameObject.GetComponent<MeshRenderer>().materials=latitudeMaterials;
    }
}
