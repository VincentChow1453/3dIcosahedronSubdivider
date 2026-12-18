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
    class MapTile{ 
        +list<MapTile> neighbors
        +List<Vector3> corners
        +Vector3 center
        +bool pentagon
        +float Latitude         %%property that calculate latitude every time its called
        +float Longitude        %%property that calculate longitude every time its called
        -Map map
        +MapTile(Vector3 bool isPentagon, Map)
    }

    %% Manages the final globe that is used in the game
    class Map::MonoBehaviour{
        +Mesh planetMesh
        +MapTile[] tiles
        +List<Region> Regions    %% Ideally, once map generation is finished, an individual region will be a contiguous set of tiles all sharing a biome.
        +float radius
        +int numTiles
        +GenerateMap() void             %%stub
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
    %% Creates an empty Map object. For every vertex in the GeodesicPolyhedron, 5/6 new triangles are created centered on it.These triangles are consolidated into a MapTile and also used to populate the Map's mesh.
    class TileConsolidator{
        +Consolidate(GeodesicPolyhedron, Map)$ void
    }
    %%GlobeGenerator sequentially calls IcosahedronGenerator,  GeodesicSubdivider, and TileConsolidator, to create the actual globe GameObject and the attached Map object. 
    class GlobeGenerator::MonoBehaviour{
        +Map map
        -int subdivides         %%affects how many tiles there are
        -float radius           %%affects physical size of the map
        +GenerateMap() Map
    }

    %%BorderDrawer is called whenever you want the borders between tiles to be redrawn. int mapMode is sent in to decide which borders between which tiles need to be drawn.
    class BorderDrawer{
        +DrawBorders(Map, enum mapMode)$ void
        -IsBorder(Maptile a, Maptile b, enum mapMode)$ bool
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
