using TMPro;
using UnityEngine;
using UnityEngine.UI;

//Controls the UI for choosing the settings used to generate the Globe. Source: GlobeGeneration.md
public class GlobeSettingsMenu : MenuParent
{
    public const int minSubdivides=0;
    public const int maxSubdivides=6;
    public const int minBands=1;
    public const int maxBands=20;

    private int numBands=10;

    [SerializeField] Slider subdividesSlider;
    [SerializeField] TMP_Text subdividesLabel;
    [SerializeField] Slider numBandsSlider;
    [SerializeField] TMP_Text numBandsLabel;
    [SerializeField] GlobeManager globeManager;
    int currentMapMode=(int)GlobeManager.MapMode.Biomes;//Matches the map mode GlobeManager.Start uses

    //Show the current values whenever the menu opens
    void OnEnable()
    {
        subdividesSlider.SetValueWithoutNotify(GlobeManager.subdivides);
        UpdateSubdividesLabel();
        numBandsSlider.SetValueWithoutNotify(numBands);
        UpdateNumBandsLabel();
    }

    //Clamps to 0-6: anything below 0 becomes 0, anything above 6 becomes 6.
    public void SetSubdivides(int num)
    {
        GlobeManager.subdivides=Mathf.Clamp(num, minSubdivides, maxSubdivides);
        UpdateSubdividesLabel();
    }

    //Sliders send a float, so the subdivides slider calls this rather than SetSubdivides directly.
    public void OnSubdividesSliderChanged(float value)
    {
        SetSubdivides(Mathf.RoundToInt(value));
    }

    //Builds a new planet from the current settings. Once seeds exist, this should pick a new random seed first.
    //Keeps the current map mode, so a new planet is shown the same way as the old one.
    public void RerollPlanet()
    {
        globeManager.RegenerateGlobe(currentMapMode, numBands);
    }

    //Map mode buttons, under the "Set Map Mode" subtitle. Each goes through GlobeManager.SetMapMode.
    public void ShowPentagons()
    {
        SetMapMode(GlobeManager.MapMode.Biomes);
    }
    //Clamps to 1-20. If a band map mode is showing, redraws it with the new number of bands.
    public void SetNumBands(int num)
    {
        numBands=Mathf.Clamp(num, minBands, maxBands);
        UpdateNumBandsLabel();
        if(currentMapMode!=(int)GlobeManager.MapMode.Biomes) globeManager.SetMapMode(currentMapMode, numBands);
    }

    //Sliders send a float, so the bands slider calls this rather than SetNumBands directly.
    public void OnNumBandsSliderChanged(float value)
    {
        SetNumBands(Mathf.RoundToInt(value));
    }

    public void ShowLatitudinalBands()
    {
        SetMapMode(GlobeManager.MapMode.Latitudes);
    }

    public void ShowLongitudinalBands()
    {
        SetMapMode(GlobeManager.MapMode.Longitudes);
    }

    private void SetMapMode(GlobeManager.MapMode mapMode)
    {
        currentMapMode=(int)mapMode;
        globeManager.SetMapMode(currentMapMode, numBands);
    }

    public void SetSeed(int seed)
    {
        Debug.Log("Stub");
    }

    public void GoToBiomeSettings()
    {
        Debug.Log("Stub");
    }

    public void SetWaterLevels(int level)
    {
        Debug.Log("Stub");
    }

    private void UpdateSubdividesLabel()
    {
        subdividesLabel.text="Subdivides: "+GlobeManager.subdivides;
    }

    private void UpdateNumBandsLabel()
    {
        numBandsLabel.text="Bands: "+numBands;
    }
}
