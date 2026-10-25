# Planning 
Strategic Map UI: 
Bottom right - 
    A toggleable minimap - Possible toggles: Off, a zoomed in view of your primary party (as described in Parties), or a minimap showing the whole globe and where you are on it.
    Map options - Different options highlight different things?
    Time options - Pause, 1x, 2x, etc.
Bottom Left - 
    A small popup screen for when you click on things, e.g. a tile, a settlement, a party, a faction, a character, etc. From this, you can select submenus which take up the whole screen.
Top Left - 
    Main Menu
    Resource bars - Two toggleable resource horizontal Bars. One shows your whole faction and one shows your selected settlement/party. 
        Color coding:
            Selected settlement/party
                If you aren't producing/using any of it, the number should be grayed out.  
                If you have a net income >= 0, it should be black. 
                If you have a net income < 0 but have some stockpiled, it should be yellow. 
                If you have a net income < 0 and have nothing stockpiled, it should go red. 
            Faction
                If no settlements aren producing/using any of it, the number should be grayed out.  
                If all settlements have a net income >= 0, it should be black. 
                If any settlement has a net income < 0 but has something stockpiled, it should go yellow
                If any settlement has a net income < 0 and has nothing stockpiled, it should go red.
        Resource Category Buttons:
            By default, the resource bar should show water, food, medicine, and any other resource with no subtypes. Resource categories like equipment, ammunition, fuel, materials, commodities, etc., should be represented as buttons. If any resources are in the red, the button should be red, else if any resources are in the yellow, it should be yellow, else if any resources are in the black, it should be black, else it should be gray. Each button opens up a vertical sub-resource bar showing the specific resources inside that category. 
        Statistics Button and Menu (Optional):
            At the end of the resource bar should be a button that opens up a statistics menu, which shows various charts about your resources.
Top Right - 
    Ethos Menu Button - 
    Tech Menu Button -
    Lists (better name pending) - 
        Basically just a combined viewer for everything in your empire. Lots of filters Ex: if you want a compact list of your settlements without searching the map, go here.


    
## Architecture

```mermaid
flowchart TD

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
