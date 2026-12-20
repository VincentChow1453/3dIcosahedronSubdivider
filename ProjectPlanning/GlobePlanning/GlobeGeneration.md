# Planning
The globe itself will be hex-based with 12 pentagons.

    
## Entity / Component Structure
https://www.youtube.com/watch?v=eJEpeUH1EMg
These classes all relate to generating the actual physical globe, not about the tiles within the globe.
```mermaid
classDiagram
    %% Some of the below classes might also contain members only detailed in other planning documents

    %% Temporary object used to make a sphere shape. A geodesic polyhedron is a triangular approximation of a sphere and is a necessary step for this method of tile-based sphere generation.
    class GeodesicPolyhedron{
        +List~Vector3~ vertices
        +List~int~ triangles
        +float radius
        +GeodesicPolyhedron(float newRadius)
    }

    %% The tiles that make up the final globe that is used in the game
    class GlobeTile{
        +List~GlobeTile~ neighbors
        +List~Vector3~ corners
        +Vector3 center
        +int firstVertexIndex
        +bool pentagon
        %% Latitude and Longitude are properties that are calculated every time they're called
        +float Latitude
        +float Longitude
        -Globe globe
        +GlobeTile(Vector3 newCenter, bool isPentagon, Globe newGlobe)
    }

    %% The final globe that is used in the game
    class Globe{
        <<MonoBehaviour>>
        +Mesh GlobeMesh
        +GlobeTile[] tiles
        %% Ideally, once globe generation is finished, an individual region will be a contiguous set of tiles all sharing a biome.
        +List~Region~ regions
        +float radius
        +int numTiles
        +int numBiomes
        +int numRegions
    }

    %% Generates the Geodesic Polyhedron above. The polyhedron created is a 20 sided dice.
    class IcosahedronGenerator{
        +Generate(float radius)$ GeodesicPolyhedron
    }

    %% Recursively divides each triangle in the Geodesic Polyhedron into 4 smaller ones.
    class GeodesicSubdivider{
        +Subdivide(GeodesicPolyhedron globe, int numSubdivides)$ GeodesicPolyhedron
        %% hashTable is a Dictionary of (int,int) to int: two vertex indices to the index of the vertex between them
        +GetMidpointIndex(int a, int b, List~Vector3~ newVertices, Dictionary hashTable, float radius)$ int
    }

    %% Makes the tiles more regular in shape. Treats every edge as a spring whose rest length is the average edge length, then pushes the vertices back onto the sphere.
    %% Only vertex positions change, so the 12 pentagons are still vertices 0-11.
    class GeodesicRelaxer{
        +Relax(GeodesicPolyhedron globe, int iterations, float strength)$ GeodesicPolyhedron
        -AverageEdgeLength(Vector3[] vertices, List~int~[] vertexNeighbors)$ float
        -BuildVertexNeighbors(GeodesicPolyhedron globe)$ List~int~[]
    }

    %% Fills in the Globe. For every vertex in the GeodesicPolyhedron, 5/6 new triangles are created centered on it. These triangles are consolidated into a GlobeTile and also used to populate the Globe's mesh.
    class TileConsolidator{
        +Consolidate(GeodesicPolyhedron tempPolyhedron, Globe newGlobe)$ void
        -MakeNeighbors(GlobeTile tile1, GlobeTile tile2, GlobeTile tile3)$ void
        -CreateGlobeMesh(Globe globe)$ Mesh
        -SortCornersAndNeighbors(GlobeTile tile)$ void
    }

    %% BorderDrawer is called whenever you want the borders between tiles to be redrawn. The MapMode decides which borders between which tiles need to be drawn.
    class BorderDrawer{
        +DrawBorders(Globe currGlobe, MapMode mode)$ void
        -IsBorder(GlobeTile a, GlobeTile b, MapMode mode)$ bool
    }

    class MapMode{
        <<enumeration>>
        %% Every edge is made a border
        Default
    }

    %% GlobeManager uses all of the other classes defined here to generate the globe. It also manages things like the mesh materials, regions, and biomes.
    class GlobeManager{
        <<MonoBehaviour>>
        +Globe globe
        %% affects how many tiles there are. Set by GlobeSettingsMenu, which keeps it in 0-6
        +int subdivides$
        %% affects physical size of the globe
        +float radius$
        -int relaxIterations
        -float relaxStrength
        -Material hexagon_material
        -Material pentagon_material
        -Material[] tileMaterials
        %% Builds the globe from the current settings, deleting the old globe's mesh first. Calls GenerateGlobe() and ApplyRegionsToMesh().
        +RegenerateGlobe() void
        +GenerateGlobe() void
        %% Creates a submesh for every biome, and then applies that submesh to every region based off their biome. Currently a stub that only splits pentagons from hexagons.
        +ApplyRegionsToMesh(List~Region~ regions) void
    }

    %% For now, only pentagons and hexagons get different materials. Eventually each unique biome will have an entry.
    class Biomes{
        <<enumeration>>
        Pentagon
        Hexagon
    }

    %% Defined in TileGeneration.md
    class Region
    class RegionGenerator

    %% GlobeSettingsMenu, which sets subdivides and calls RegenerateGlobe(), is defined in UI/Menus.md

    %% ---- Relations ----
    %% Ownership: a Globe owns its tiles and regions, and each tile points back to its Globe and to its neighbors
    Globe "1" *-- "many" GlobeTile : tiles
    Globe o-- Region : regions
    GlobeTile --> Globe : globe
    GlobeTile --> "5-6" GlobeTile : neighbors

    %% Generation pipeline: each step takes or makes a GeodesicPolyhedron
    IcosahedronGenerator ..> GeodesicPolyhedron : creates
    GeodesicSubdivider ..> GeodesicPolyhedron : subdivides
    GeodesicRelaxer ..> GeodesicPolyhedron : relaxes
    TileConsolidator ..> GeodesicPolyhedron : reads
    TileConsolidator ..> Globe : fills in
    TileConsolidator ..> GlobeTile : creates
    BorderDrawer ..> Globe : writes border data to GlobeMesh
    BorderDrawer ..> MapMode : uses

    %% Who calls whom
    GlobeManager --> Globe : globe
    GlobeManager ..> IcosahedronGenerator : uses
    GlobeManager ..> GeodesicSubdivider : uses
    GlobeManager ..> GeodesicRelaxer : uses
    GlobeManager ..> TileConsolidator : uses
    GlobeManager ..> BorderDrawer : uses
    GlobeManager ..> RegionGenerator : uses
    GlobeManager *-- Biomes : nested enum
```
