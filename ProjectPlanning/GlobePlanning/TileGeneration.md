# Planning
## Architecture

%% TileGeneration also includes creating submeshes of each biome and texturing them.
```mermaid
flowchart TD
%% Some of the below classes might also contain members only detailed in other planning documents
    class MapTile{
        +Region parentRegion
        +RegionBiome() Biome                    
        +Settlement settlementSlot            
        +List<Feature> features     
        +ShadeToBorder() void                
    }
    class Region{  
        +List<MapTile> MapTiles
        +Biome regionBiome
        +String name                 
    }
    class Feature{
        <<abstract>>
        +Name()* String                %% Each subclass should have its own name.
        -MapTile parentTile            %% 

    }
    class Biome{
        <<abstract>>
        +Name()* String                 %% Each subclass has its own name
        +map Map                        
        +mesh Mesh                      %% The mash of the map 
        +int submeshIndex               %% Each biome has its own submesh within Mesh, so they can have unique appearances.

        %%I don't quite know how materials/mesh textures work yet, but I imagine I'll have to include members for that too.
    }
    class RegionGenerator{
        -List<Biome> allBiomes
        +GenerateRegions() List<Region> %% This will probably stay as a stub for a long time.
        -
    }
    class Map

```

## Entity / Component Structure

```mermaid
classDiagram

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
