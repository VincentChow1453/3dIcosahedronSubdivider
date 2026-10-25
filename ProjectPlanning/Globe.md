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
        +Vector3[] vertices
        +int[] triangles
        +float radius
    }
    class MapTile{ 
        +Mesh mesh      %%Might be better to move this to Map
        +bool pentagon
        +MapTile[] neighbors
        +float latitude
        +floatlongitude
        +vector3 centerPosition 
        +SetNeighbors(MapTile[] newNeighbors) void
    }
    class Map{
        +MapTile[] tiles
        +MapTile northPole %%Might be useful in the future
        +MapTile southPole
        +int radius
    }
    class IcosahedronGenerator{
        -GeodesicPolyhedron Icosahedron
        +Generate(int radius) GeodesicPolyhedron
    }
    class IcosahedronSubdivider{
        +Subdivide(GeodesicPolyhedron icosphere, int numDivisions, int radiux) GeodesicPolyhedron
        -Normalize(Vector3 vertices, int[] triangle) void
    }
    class TileConsolidator{%%Combines triangles into pentagon/hexagon meshes for tiles
        -MapTile[] tiles
        +Consolidate(GeodesicPolyhedron geodesicPolyhedron) Map
    }
    class MapGenerator{
        -GeodesicPolyhedron tempGlobe
        -IcosahedronGenerator initialGenerator
        -IcosahedronSubdivider subdivider
        -TileConsolidator consolidator
        -int subdivisions   %%affects how many tiles there are
        -int radius         %%affects physical size of the map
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
