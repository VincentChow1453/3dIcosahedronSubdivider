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
    public void SetMapMode(int mapMode, int numSubmeshes = 10)
    {
        if (mapMode == (int)MapMode.Biomes)
        {
            numSubmeshes = System.Enum.GetValues(typeof(BiomesID)).Length;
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
            int submeshIndex=GetSubmeshIndex(currTile,numSubmeshes,mapMode);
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
        globe.gameObject.GetComponent<MeshRenderer>().materials=GetMapmodeMaterials(mapMode, numSubmeshes);
    }
    private int GetSubmeshIndex(GlobeTile currTile, int numSubmeshes, int mapMode)
    {
        if(mapMode == (int)MapMode.Biomes)
        {
            return (int)currTile.BiomeID;
        }
        if (mapMode == (int)MapMode.Latitudes)
        {
            return Mathf.Clamp((int)((currTile.Latitude+90)/180f*numSubmeshes),0, numSubmeshes-1);
        }
        if (mapMode == (int)MapMode.Longitudes)
        {
            return Mathf.Clamp((int)((currTile.Longitude+180)/360f*numSubmeshes),0,numSubmeshes-1);
        }
        throw new Exception("GetSubmeshIndex was called with an invalid mapMode.");
    } 
    private Material[] GetMapmodeMaterials(int mapMode, int numSubmeshes)
    {
        if(mapMode==(int)MapMode.Biomes)
        {
            return tileMaterials;
        }
        if(mapMode==(int)MapMode.Latitudes || mapMode==(int)MapMode.Longitudes)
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
