## Architecture
```mermaid
classDiagram
    %% Parent class for all menu classes. Each menu is a panel GameObject; opening or closing a menu just turns its panel on or off.
    %% Based on the menu setup in 2DTankGame-SurvivorsLike. When there are several menus that open each other, add static references
    %% to them here and a MenuManager that fills them in on Awake.
    class MenuParent{
        <<MonoBehaviour>>
        +Activate() void
        +Deactivate() void
    }

    %% Globe Settings Menu is used to control a UI interface and decide what settings are used to generate the Globe.
    class GlobeSettingsMenu{
        +const int minSubdivides$
        +const int maxSubdivides$
        -Slider subdividesSlider
        -TMP_Text subdividesLabel
        -GlobeManager globeManager
        %% The map mode last picked with the map mode buttons. RerollPlanet passes it on so a new planet keeps the same map mode.
        -int currentMapMode
        +const int minBands$
        +const int maxBands$
        %% Number of latitude/longitude bands, 1-20. Passed to GlobeManager.SetMapMode and RegenerateGlobe.
        -int numBands
        -Slider numBandsSlider
        -TMP_Text numBandsLabel
        %% Clamps to 1-20, and redraws the globe if a band map mode is showing
        +SetNumBands(int num) void
        %% Sliders send a float, so the bands slider calls this rather than SetNumBands directly
        +OnNumBandsSliderChanged(float value) void
        -UpdateNumBandsLabel() void
        %% Updates the slider and label to the current values whenever the menu opens
        -OnEnable() void
        %% Clamps to 0-6. Everything except for this and RerollPlanet will be a stub for a long time.
        +SetSubdivides(int num) void
        %% Sliders send a float, so the subdivides slider calls this rather than SetSubdivides directly
        +OnSubdividesSliderChanged(float value) void
        %% Calls RegenerateGlobe(currentMapMode). Once seeds exist, this should pick a new random seed first.
        +RerollPlanet() void
        %% Map mode buttons under the "Set Map Mode" subtitle. Each calls SetMapMode, which records currentMapMode and calls GlobeManager.SetMapMode.
        +ShowPentagons() void
        +ShowLatitudinalBands() void
        +ShowLongitudinalBands() void
        -SetMapMode(MapMode mapMode) void
        +SetSeed(int seed) void
        +GoToBiomeSettings() void
        +SetWaterLevels(int level) void
        -UpdateSubdividesLabel() void
    }

    %% Defined in GlobePlanning/GlobeGeneration.md
    class GlobeManager

    %% ---- Relations ----
    MenuParent <|-- GlobeSettingsMenu
    GlobeSettingsMenu --> GlobeManager : sets subdivides, calls RegenerateGlobe and SetMapMode
```
