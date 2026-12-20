# Planning
## Architecture

%% TileGeneration also includes creating submeshes of each biome and texturing them.
```mermaid
flowchart TD
%% Some of the below classes might also contain members only detailed in other planning documents
    class GlobeTile{
        +Region parentRegion
        +RegionBiome() Biome                    
        +Settlement settlementSlot            
        +List<Feature> features     
    }
    class Region{  
        +List<GlobeTile> GlobeTiles
        +Biome regionBiome
        +String name                 
    }
    class Feature{
        <<abstract>>
        +Name()* String                %% Each subclass should have its own name.
        -GlobeTile parentTile            %% 

    }
    class Biome{
        <<abstract>>
        +Name()* String                 %% Each subclass has its own name
        +globe Globe                        
        +mesh Mesh                      %% The mash of the map 
        +int submeshIndex               %% Each biome has its own submesh within Mesh, so they can have unique appearances.

        %%I don't quite know how materials/mesh textures work yet, but I imagine I'll have to include members for that too.
    }
    class RegionGenerator{
        +GenerateRegions() List<Region>  
    }
    class GlobeManager::MonoBehaviour{
        +Globe globe
        -List<Biome> allBiomes
    }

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
