# Planning
The globe itself will be hex-based with 12 pentagons.

    
## Architecture


```mermaid
flowchart TD

```

## Entity / Component Structure
https://www.youtube.com/watch?v=eJEpeUH1EMg
%%These classes all relate to generating the actual physical globe, not about the tiles within the globe.
```mermaid
classDiagram
%% Some of the below classes might also contain members only detailed in other planning documents
    %% Temporary object used to make a sphere shape. A geodesic polyhedron is a triangular approximation of a sphere and is a necessary step for this method of tile-based sphere generation.
    class GeodesicPolyhedron{  
        +List<Vector3> vertices
        +List<Vector3> triangles
        +float radius
        +GeodesicPolyhedron(float newRadius)
    }

    %% The tiles that make up the final globe that is used in the game
    class GlobeTile{ 
        +list<GlobeTile> neighbors
        +List<Vector3> corners
        +Vector3 center
        +bool pentagon
        +float Latitude         %%property that calculate latitude every time its called
        +float Longitude        %%property that calculate longitude every time its called
        -Globe globe
        +GlobeTile(Vector3 bool isPentagon, Globe)
    }

    %% Manages the final globe that is used in the game
    class Globe::MonoBehaviour{
        +Mesh GlobeMesh
        +GlobeTile[] tiles
        +List<Region> Regions    %% Ideally, once map generation is finished, an individual region will be a contiguous set of tiles all sharing a biome.
        +float radius
        +int numTiles
        +GenerateGlobe() void             %%stub
        -GenerateBiomes() void          %%stub
        -const int numBiomes
        -const int numRegions
    }

    %% Generates the Geodesic Polyhedron above. The polyhedron created is a 20 sided dice.
    class IcosahedronGenerator{
        +Generate(float radius)$ GeodesicPolyhedron
    }
    %% Recursively divides each triangle in the Geodesic Polyhedron into 4 smaller ones. 
    class GeodesicSubdivider{
        +Subdivide(GeodesicPolyhedron globe, int numSubdivides)$ GeodesicPolyhedron
        +GetMidpointIndex(int a, int b, List<Vector3> newVertices, Dictionary<(int,int),int> hashTable, float radius) int*
    }
    %% Creates an empty Globe object. For every vertex in the GeodesicPolyhedron, 5/6 new triangles are created centered on it.These triangles are consolidated into a GlobeTile and also used to populate the Globe's mesh.
    class TileConsolidator{
        +Consolidate(GeodesicPolyhedron, Globe)$ void
    }
    %%BorderDrawer is called whenever you want the borders between tiles to be redrawn. int mapMode is sent in to decide which borders between which tiles need to be drawn.
    class BorderDrawer{
        +DrawBorders(Globe, enum mapMode)$ void
        -IsBorder(GlobeTile a, GlobeTile b, enum mapMode)$ bool
    }
    %%GlobeManager uses all of the other classes defined here to generate the map. It also manages things like the mesh materials, regions, and biomes. 
    class GlobeManager::MonoBehaviour{
        +Globe globe
        -int subdivides         %%affects how many tiles there are
        -float radius           %%affects physical size of the map
        +GenerateGlobe() Globe
        +ApplyRegionsToMesh()   %%Creates a submesh for every biome, and then applies that submesh to every region based off their biome.
        +RegenerateGlobe() %% Deletes the current Globe and Calles GenerateGlobe()
    }

    %%Globe Settings Menu is used to control a UI interface and decide what settings are used to generate the Globe.
    class GlobeSettingsMenu::MonoBehaviour{
        
        +SetSubdivides(int num)%%Everything except for this will be a stub for a long time.
        +RerollPlanet() %% Calls REgenerateGlobe().
        
        +SetSeed(int seed) 
        +GoToBiomeSettings()
        +SetWaterLevels(int level)

    }



```

## Data Models

```mermaid
erDiagram

```

## Interactions

```mermaid
sequenceDiagram

```

## States

```mermaid
stateDiagram-v2

```

## Roadmap

```mermaid
gantt
    dateFormat  YYYY-MM-DD
    title       Project Roadmap
```
