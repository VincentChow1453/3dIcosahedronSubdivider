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
        %% Updates the slider and label to the current values whenever the menu opens
        -OnEnable() void
        %% Clamps to 0-6. Everything except for this and RerollPlanet will be a stub for a long time.
        +SetSubdivides(int num) void
        %% Sliders send a float, so the subdivides slider calls this rather than SetSubdivides directly
        +OnSubdividesSliderChanged(float value) void
        %% Calls RegenerateGlobe(). Once seeds exist, this should pick a new random seed first.
        +RerollPlanet() void
        +SetSeed(int seed) void
        +GoToBiomeSettings() void
        +SetWaterLevels(int level) void
        -UpdateSubdividesLabel() void
    }

    %% Defined in GlobePlanning/GlobeGeneration.md
    class GlobeManager

    %% ---- Relations ----
    MenuParent <|-- GlobeSettingsMenu
    GlobeSettingsMenu --> GlobeManager : sets subdivides, calls RegenerateGlobe
```
