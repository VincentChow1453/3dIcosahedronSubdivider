# Planning
The globe itself will be hex-based with 12 pentagons.

    
## Architecture


```mermaid
flowchart TD

```

## Entity / Component Structure
https://www.youtube.com/watch?v=eJEpeUH1EMg
```mermaid
classDiagram
%%Making the actual physical globe
    class GeodesicPolyhedron{  %%Temporary object used to make a sphere shape. A geodesic polyhedron is a triangular approximation of a sphere
        +List<Vector3> vertices
        +List<Vector3> triangles
        +float radius
        +GeodesicPolyhedron(float newRadius)
    }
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
    class Map::MonoBehaviour{
        +Mesh planetMesh
        +MapTile[] tiles
        +List<List<MapTile>> Regions    %% Ideally, once map generation is finished, an individual region will be a contiguous
                                        %% set of tiles all sharing a biome.
        +float radius
        +int numTiles
        +GenerateMap() void             %%stub
        -GenerateBiomes() void          %%stub
        -const int numBiomes
        -const int numRegions
    }
    %% Everything below here is just to create the physical tiles of the map.
    class IcosahedronGenerator{
        +Generate(float radius)$ GeodesicPolyhedron
    }
    class IcosahedronSubdivider{
        +Subdivide(GeodesicPolyhedron globe, int numSubdivides)$ GeodesicPolyhedron
        +GetMidpointIndex(int a, int b, List<Vector3> newVertices, Dictionary<(int,int),int> hashTable, float radius) int*
    }
    class TileConsolidator{%%Combines triangles into pentagon/hexagon meshes for tiles
        +Consolidate(GeodesicPolyhedron geodesicPolyhedron, Map newMap)$
    }
    class GlobeGenerator::MonoBehaviour{
        +Map map
        -int subdivides         %%affects how many tiles there are
        -float radius           %%affects physical size of the map
        +GenerateMap() Map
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
