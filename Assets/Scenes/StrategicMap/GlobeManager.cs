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
    public enum BorderMode{Default}//By default, every edge should make a border.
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
    //Recolors the current globe. Lets other classes (like GlobeSettingsMenu) change the map mode without needing tileMaterials.
    public void SetMapMode(int mapMode, int numBands=10)
    {
        MapModeDrawer.SetMapMode(globe, mapMode, tileMaterials, numBands);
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
        BorderDrawer.DrawBorders(globe, (int)BorderMode.Default);        
    } 
    
}
