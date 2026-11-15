# Planning
The map should be a Rimworld style hex tile based map stretched over a 3d globe. Within each tile should be terrain, settlements, features. I'm thinking of splitting off connections from features, i.e. roads and railways. Moving individual parties should consist simply of selecting said parties and clicking where you want them to go. On the strategic map, the timescale can be greatly increased. From the strategic map, most decisions can be made, including party management, settlement management, faction management, diplomacy, trade, etc.


Regions: Every tile of the planet should be divided into certain regions. A region is a contiguous group of map tiles that share a single biome.

Tile Attributes:  Every tile should have a biome, a list of features, and a settlement slot.
    Biomes: Each tile can only have one biome. Most biomes effects should have an effect on: travel speed, protection from the weather/sun, and battle terrain.
        Ex Biomes: 
            Sandy deserts are by far the most common biome, are large, are prone to sandstorms, provide no shelter from the sun, have no water, are moderately traversible by vehicle, are barely traversible by foot, and hard to construct on; 
            Mountains spawn in large mountain ranges and have mountain passes passing through them. They provide medium of protection from the sun and a tiny amount of water. Mountains themselves are incredibly difficult to traverse and build on, but mountain passes are easier to traverse and build on;  
            Salt flats are small biomes, provide a small amount of brine, are only traversibly by vehicles, and increase maintenance costs for vehicles and structures.
    Features: Every tile should have a list of modifiers called features.  They can have 1, none, or many features.
        Minor Features: These features should be randomly generated. There's not much to say about their effects and generation, as each feature should be pretty unique.
            Ex features: Scrap fields are quite common, spawn in large patches consisting of several tiles, and can provide a lot of basic resources; Geothermal hotspots are unique to mountains, spawn in medium patches consisting of a few tiles, and provide lots of energy; Mountain passes are also unique to mountains, generate in small lines, and are much easier to traverse.; Sunken ruins are unique to sandy deserts, spawn in singular tiles, and can provide advanced resources and archaeotech.
        Major Features: These features should also be randomly generated but are unique, and each tile can only have 1 major feature at most. Most of these features facilitate the creation of a settlement by providing water and/or shelter from the climate. Their effects should be major 
            Example features: 
                Borehole (Massive hole to the center of the planet) - Access to raw minerals, good shelter from the weather, access to the deepest aquifers, easy access to geothermal power; 
                Crashed Cruiser - Amazing protection from weather and attack. Non-renewable massive source of advanced resources. Several irreplaceable buildings, like life support systems that can support a certain number of pops, reducing their consumption greatly, high quality housing, laser turrets, advanced generator, 3d printers, etc; 
                Hidden Oasis - Hidden feature, can only be seen by being in the same tile. Huge water and food output, but too much unsustainable extraction could deplete it, but sustainable extraction could maintain it forever' 
                Archaeotech Mass driver - Access to trade with random remnants in space, most notably the ice miners who send ice down to a neighboring tile. 
    Settlement Slot: Every tile can have 1 settlement in them. Settlements are covereed in another file.

Storms:

    
## Architecture

%%Currently, this is only planned out so far as to allow me to texture the map
```mermaid
flowchart TD
    %% Also contains members defined in GlobeGeneration.md
    class MapTile{
        +Region parentRegion
        +Biome RegionBiome                %% Property to access the region's biome.
        +Settlement settlementSlot            
        +List<Feature> features     
        +ShadeToBorder() void               %% To draw borders, I think I'm going to utilize the shader.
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
        +map Map                        %% Necessary
        +mesh Mesh                      %% The mash of the map 
        +int submeshIndex               %% Each biome has its own submesh within Mesh, so they can have unique appearances.
        
        %%I don't quite know how materials/mesh textures work yet, but I imagine I'll have to include members for that too.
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
